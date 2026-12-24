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
        new HeadingRow(T("Wi-Fi networks")),
        new LiveRows(T("Wi-Fi networks"), ReadWirelessAsync, "", T("Looking for networks…")),
        new HeadingRow(T("Bluetooth devices")),
        new ViewRow(T("Bluetooth devices"), () => new BluetoothView(services.Bluetooth, services.Radios, theme, owner)),
        new HeadingRow("VPN"),
        new LiveRows("VPN", ReadVpnAsync),
        new HeadingRow("Proxy"),
        new LiveRows("Proxy", ReadProxyAsync)
    ];

    private async Task<IReadOnlyList<PreferenceRow>> ReadWirelessAsync(Action refresh)
    {
        var scan = await services.Wireless.ScanAsync();
        if (scan.Access == WirelessAccess.NoAdapter) return [new InformationRow(T("This PC has no Wi-Fi adapter turned on"), "")];
        if (scan.Access == WirelessAccess.Denied) return [new ActionRow(T("Windows did not allow the list of networks"), "Windows ↗", () => Open("privacy-location"), T("Allow location: Windows treats the networks nearby as part of it."))];
        var rows = scan.Networks.Select(network => (PreferenceRow)CreateNetwork(network, refresh)).ToList();
        rows.Add(new ActionRow(T("List of networks"), T("Refresh"), () => RowActions.Run(refresh)));
        return rows;
    }

    private ActionRow CreateNetwork(WirelessNetwork network, Action refresh)
    {
        string[] strengths = [T("very weak"), T("weak"), T("medium"), T("good"), T("excellent")];
        var note = T($"Signal {strengths[Math.Clamp(network.Bars, 0, 4)]}{(network.IsProtected ? T(", with password") : T(", open"))}");
        return network.IsConnected
            ? new ActionRow(network.Name, T("Disconnect"), async () =>
            {
                await services.Wireless.DisconnectAsync();
                refresh();
            }, T($"Connected. {note}"))
            : new ActionRow(network.Name, T("Connect"), () => ConnectAsync(network.Name, refresh), note);
    }

    private async Task ConnectAsync(string name, Action refresh)
    {
        var result = await services.Wireless.ConnectAsync(name, null);
        while (result == WirelessResult.NeedsPassword)
        {
            var prompt = new PasswordPromptWindow(T("Wi-Fi password"), T($"Type the password of the network {name}."), theme) { Owner = owner };
            if (prompt.ShowDialog() != true) return;
            result = await services.Wireless.ConnectAsync(name, prompt.Value);
        }
        if (result == WirelessResult.Failed) throw new InvalidOperationException(T($"Could not connect to the network {name}."));
        refresh();
    }

    private async Task<IReadOnlyList<PreferenceRow>> ReadVpnAsync(Action refresh)
    {
        var connections = await Task.Run(services.Vpn.GetAll);
        var rows = connections.Select(connection => (PreferenceRow)new ActionRow(connection.Name, connection.IsConnected ? T("Disconnect") : T("Connect"), async () =>
        {
            if (connection.IsConnected) await services.Vpn.DisconnectAsync(connection.Name);
            else await services.Vpn.ConnectAsync(connection.Name);
            refresh();
        }, connection.IsConnected ? T("Connected", "feminine") : T("The user name and password are asked for in the window of Windows."))).ToList();
        rows.Add(new ActionRow(connections.Count == 0 ? T("No VPN added") : T("Add another VPN"), "Windows ↗", () => Open("network-vpn")));
        return rows;
    }

    private async Task<IReadOnlyList<PreferenceRow>> ReadProxyAsync(Action refresh)
    {
        var current = await Task.Run(services.Proxy.Read);
        return
        [
            SwitchRow.Create(T("Use a proxy"), () => services.Proxy.Read().IsEnabled, value => services.Proxy.Write(services.Proxy.Read() with { IsEnabled = value })),
            new ActionRow(T("Address and port"), T("Change"), () => EditProxyAsync(T("Proxy address"), current.Address, "servidor:porta", value => current with { Address = value }, refresh), current.Address.Length > 0 ? current.Address : T("Not set")),
            new ActionRow(T("Addresses without proxy"), T("Change"), () => EditProxyAsync(T("Addresses without proxy"), current.Exceptions, "localhost;*.empresa.local;<local>", value => current with { Exceptions = value }, refresh), current.Exceptions.Length > 0 ? current.Exceptions : T("None"))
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
