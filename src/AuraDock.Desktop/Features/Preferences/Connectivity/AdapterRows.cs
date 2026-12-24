using System.Windows;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Computer.Connectivity.Adapters;

namespace AuraDock.Desktop.Features.Preferences.Connectivity;

internal sealed class AdapterRows(INetworkAdapters adapters, ShellTheme theme, Window owner)
{
    private static readonly TimeSpan SettleTime = TimeSpan.FromSeconds(2);

    private static readonly (string Text, string[] Servers)[] Providers =
    [
        ("Cloudflare", ["1.1.1.1", "1.0.0.1"]),
        ("Google", ["8.8.8.8", "8.8.4.4"]),
        ("Quad9", ["9.9.9.9", "149.112.112.112"]),
        ("AdGuard, sem anúncios", ["94.140.14.14", "94.140.15.15"])
    ];

    public IReadOnlyList<PreferenceRow> Create() => [new LiveRows("DNS, IP fixo e perfil da rede", ReadAsync, "", "Lendo conexões…")];

    private async Task<IReadOnlyList<PreferenceRow>> ReadAsync(Action refresh)
    {
        var connected = await Task.Run(adapters.GetConnected);
        var rows = new List<PreferenceRow>();
        foreach (var adapter in connected)
        {
            rows.Add(new HeadingRow($"Endereço e DNS de {adapter.Name}"));
            rows.Add(new ChoiceRow("DNS", () => CreateDns(adapter, refresh), $"Em uso: {string.Join(", ", adapter.DnsServers)}. Exige administrador."));
            rows.Add(new ChoiceRow("Endereço IP", () => CreateAddress(adapter, refresh), $"Em uso: {adapter.Address}. Um endereço fixo ajuda quando outro aparelho precisa achar este PC."));
            if (adapter.IsPrivate is { } isPrivate) rows.Add(new ChoiceRow("Perfil da rede", () =>
            [
                new ChoiceItem("Particular", isPrivate, () => ChangeAsync(() => adapters.SetPrivateAsync(adapter, true), refresh)),
                new ChoiceItem("Pública", !isPrivate, () => ChangeAsync(() => adapters.SetPrivateAsync(adapter, false), refresh))
            ], "Particular deixa outros aparelhos da rede verem este PC. Use só em casa ou no trabalho."));
        }
        rows.Add(new ActionRow("Limpar o cache de DNS", "Limpar", adapters.FlushDnsAsync, "Ajuda quando um site mudou de endereço e não abre."));
        return rows;
    }

    private List<ChoiceItem> CreateDns(AdapterSettings adapter, Action refresh)
    {
        var known = Providers.FirstOrDefault(provider => !adapter.HasAutomaticDns && provider.Servers.SequenceEqual(adapter.DnsServers)).Text;
        var items = new List<ChoiceItem> { new("Do roteador", adapter.HasAutomaticDns, () => ChangeAsync(() => adapters.SetDnsAsync(adapter, []), refresh)) };
        items.AddRange(Providers.Select(provider => new ChoiceItem(provider.Text, provider.Text == known, () => ChangeAsync(() => adapters.SetDnsAsync(adapter, provider.Servers), refresh))));
        items.Add(new ChoiceItem("Outro", !adapter.HasAutomaticDns && known is null, () => AskDnsAsync(adapter, refresh)));
        return items;
    }

    private List<ChoiceItem> CreateAddress(AdapterSettings adapter, Action refresh) =>
    [
        new("Automático", adapter.HasAutomaticAddress, () => ChangeAsync(() => adapters.UseAutomaticAddressAsync(adapter), refresh)),
        new("Fixar o atual", !adapter.HasAutomaticAddress, () => ChangeAsync(() => adapters.FixAddressAsync(adapter, adapter.Address), refresh)),
        new("Fixar outro", false, () => AskAddressAsync(adapter, refresh))
    ];

    private Task AskDnsAsync(AdapterSettings adapter, Action refresh)
    {
        var prompt = new TextPromptWindow("Servidores DNS", string.Join(", ", adapter.DnsServers), theme, "1.1.1.1, 8.8.8.8") { Owner = owner };
        return prompt.ShowDialog() == true ? ChangeAsync(() => adapters.SetDnsAsync(adapter, AddressRules.ReadServers(prompt.Value)), refresh) : Task.CompletedTask;
    }

    private Task AskAddressAsync(AdapterSettings adapter, Action refresh)
    {
        var prompt = new TextPromptWindow("Endereço fixo", adapter.Address, theme, "192.168.0.50") { Owner = owner };
        return prompt.ShowDialog() == true ? ChangeAsync(() => adapters.FixAddressAsync(adapter, prompt.Value.Trim()), refresh) : Task.CompletedTask;
    }

    // The connection takes a moment to come back, and would look like it had disappeared.
    private static async Task ChangeAsync(Func<Task> change, Action refresh)
    {
        await change();
        await Task.Delay(SettleTime);
        refresh();
    }
}
