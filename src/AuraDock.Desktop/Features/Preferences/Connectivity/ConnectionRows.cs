using System.Windows;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Connectivity.Bluetooth;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Computer.Connectivity.Adapters;
using AuraDock.UseCases.Computer.Connectivity.Wireless;

namespace AuraDock.Desktop.Features.Preferences.Connectivity;

// Wi-Fi, Bluetooth, VPN and proxy.
internal sealed class ConnectionRows(ConnectionServices services, Action<string> openWindowsPage, ShellTheme theme, Window owner)
{
    public IReadOnlyList<PreferenceRow> Create() =>
    [
        new HeadingRow("Redes Wi-Fi"),
        new LiveRows("Redes Wi-Fi", ReadWirelessAsync, "", "Procurando redes…"),
        new HeadingRow("Aparelhos Bluetooth"),
        new ViewRow("Aparelhos Bluetooth", () => new BluetoothView(services.Bluetooth, services.Radios, theme, owner)),
        new HeadingRow("VPN"),
        new LiveRows("VPN", ReadVpnAsync),
        new HeadingRow("Proxy"),
        new LiveRows("Proxy", ReadProxyAsync)
    ];

    private async Task<IReadOnlyList<PreferenceRow>> ReadWirelessAsync(Action refresh)
    {
        var scan = await services.Wireless.ScanAsync();
        if (scan.Access == WirelessAccess.NoAdapter) return [new InformationRow("Este PC não tem um adaptador Wi-Fi ligado", "")];
        if (scan.Access == WirelessAccess.Denied) return [new ActionRow("O Windows não liberou a lista de redes", "Windows ↗", () => Open("privacy-location"), "Permita a localização: o Windows trata as redes por perto como parte dela.")];
        var rows = scan.Networks.Select(network => (PreferenceRow)CreateNetwork(network, refresh)).ToList();
        rows.Add(new ActionRow("Lista de redes", "Atualizar", () => RowActions.Run(refresh)));
        return rows;
    }

    private ActionRow CreateNetwork(WirelessNetwork network, Action refresh)
    {
        string[] strengths = ["muito fraco", "fraco", "médio", "bom", "ótimo"];
        var note = $"Sinal {strengths[Math.Clamp(network.Bars, 0, 4)]}{(network.IsProtected ? ", com senha" : ", aberta")}";
        return network.IsConnected
            ? new ActionRow(network.Name, "Desconectar", async () =>
            {
                await services.Wireless.DisconnectAsync();
                refresh();
            }, $"Conectada. {note}")
            : new ActionRow(network.Name, "Conectar", () => ConnectAsync(network.Name, refresh), note);
    }

    private async Task ConnectAsync(string name, Action refresh)
    {
        var result = await services.Wireless.ConnectAsync(name, null);
        while (result == WirelessResult.NeedsPassword)
        {
            var prompt = new PasswordPromptWindow("Senha do Wi-Fi", $"Digite a senha da rede {name}.", theme) { Owner = owner };
            if (prompt.ShowDialog() != true) return;
            result = await services.Wireless.ConnectAsync(name, prompt.Value);
        }
        if (result == WirelessResult.Failed) throw new InvalidOperationException($"Não foi possível conectar à rede {name}.");
        refresh();
    }

    private async Task<IReadOnlyList<PreferenceRow>> ReadVpnAsync(Action refresh)
    {
        var connections = await Task.Run(services.Vpn.GetAll);
        var rows = connections.Select(connection => (PreferenceRow)new ActionRow(connection.Name, connection.IsConnected ? "Desconectar" : "Conectar", async () =>
        {
            if (connection.IsConnected) await services.Vpn.DisconnectAsync(connection.Name);
            else await services.Vpn.ConnectAsync(connection.Name);
            refresh();
        }, connection.IsConnected ? "Conectada" : "Usuário e senha são pedidos pela janela do Windows.")).ToList();
        rows.Add(new ActionRow(connections.Count == 0 ? "Nenhuma VPN cadastrada" : "Cadastrar outra VPN", "Windows ↗", () => Open("network-vpn")));
        return rows;
    }

    private async Task<IReadOnlyList<PreferenceRow>> ReadProxyAsync(Action refresh)
    {
        var current = await Task.Run(services.Proxy.Read);
        return
        [
            SwitchRow.Create("Usar um proxy", () => services.Proxy.Read().IsEnabled, value => services.Proxy.Write(services.Proxy.Read() with { IsEnabled = value })),
            new ActionRow("Endereço e porta", "Alterar", () => EditProxyAsync("Endereço do proxy", current.Address, "servidor:porta", value => current with { Address = value }, refresh), current.Address.Length > 0 ? current.Address : "Não definido"),
            new ActionRow("Endereços sem proxy", "Alterar", () => EditProxyAsync("Endereços sem proxy", current.Exceptions, "localhost;*.empresa.local;<local>", value => current with { Exceptions = value }, refresh), current.Exceptions.Length > 0 ? current.Exceptions : "Nenhum")
        ];
    }

    private Task EditProxyAsync(string title, string value, string hint, Func<string, ProxySettings> change, Action refresh)
    {
        var prompt = new TextPromptWindow(title, value, theme, hint) { Owner = owner };
        if (prompt.ShowDialog() != true) return Task.CompletedTask;
        // The switch may have changed since the rows were read.
        services.Proxy.Write(change(prompt.Value) with { IsEnabled = services.Proxy.Read().IsEnabled });
        return RowActions.Run(refresh);
    }

    private Task Open(string page) => RowActions.Run(() => openWindowsPage(page));
}
