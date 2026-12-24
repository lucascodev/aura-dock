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
        (T("AdGuard, without ads"), ["94.140.14.14", "94.140.15.15"])
    ];

    public IReadOnlyList<PreferenceRow> Create() => [new LiveRows(T("DNS, fixed IP and network profile"), ReadAsync, "", T("Reading connections…"))];

    private async Task<IReadOnlyList<PreferenceRow>> ReadAsync(Action refresh)
    {
        var connected = await Task.Run(adapters.GetConnected);
        var rows = new List<PreferenceRow>();
        foreach (var adapter in connected)
        {
            rows.Add(new HeadingRow(T($"Address and DNS of {adapter.Name}")));
            rows.Add(new ChoiceRow("DNS", () => CreateDns(adapter, refresh), T($"In use: {string.Join(", ", adapter.DnsServers)}. Requires administrator.")));
            rows.Add(new ChoiceRow(T("IP address"), () => CreateAddress(adapter, refresh), T($"In use: {adapter.Address}. A fixed address helps when another device needs to find this PC.")));
            if (adapter.IsPrivate is { } isPrivate) rows.Add(new ChoiceRow(T("Network profile"), () =>
            [
                new ChoiceItem(T("Private"), isPrivate, () => ChangeAsync(() => adapters.SetPrivateAsync(adapter, true), refresh)),
                new ChoiceItem(T("Public"), !isPrivate, () => ChangeAsync(() => adapters.SetPrivateAsync(adapter, false), refresh))
            ], T("Private lets other devices on the network see this PC. Use it only at home or at work.")));
        }
        rows.Add(new ActionRow(T("Clear the DNS cache"), T("Clear"), adapters.FlushDnsAsync, T("Helps when a site changed its address and does not open.")));
        return rows;
    }

    private List<ChoiceItem> CreateDns(AdapterSettings adapter, Action refresh)
    {
        var known = Providers.FirstOrDefault(provider => !adapter.HasAutomaticDns && provider.Servers.SequenceEqual(adapter.DnsServers)).Text;
        var items = new List<ChoiceItem> { new(T("From the router"), adapter.HasAutomaticDns, () => ChangeAsync(() => adapters.SetDnsAsync(adapter, []), refresh)) };
        items.AddRange(Providers.Select(provider => new ChoiceItem(provider.Text, provider.Text == known, () => ChangeAsync(() => adapters.SetDnsAsync(adapter, provider.Servers), refresh))));
        items.Add(new ChoiceItem(T("Other"), !adapter.HasAutomaticDns && known is null, () => AskDnsAsync(adapter, refresh)));
        return items;
    }

    private List<ChoiceItem> CreateAddress(AdapterSettings adapter, Action refresh) =>
    [
        new(T("Automatic"), adapter.HasAutomaticAddress, () => ChangeAsync(() => adapters.UseAutomaticAddressAsync(adapter), refresh)),
        new(T("Fix the current one"), !adapter.HasAutomaticAddress, () => ChangeAsync(() => adapters.FixAddressAsync(adapter, adapter.Address), refresh)),
        new(T("Fix another one"), false, () => AskAddressAsync(adapter, refresh))
    ];

    private Task AskDnsAsync(AdapterSettings adapter, Action refresh)
    {
        var prompt = new TextPromptWindow(T("DNS servers"), string.Join(", ", adapter.DnsServers), theme, "1.1.1.1, 8.8.8.8") { Owner = owner };
        return prompt.ShowDialog() == true ? ChangeAsync(() => adapters.SetDnsAsync(adapter, AddressRules.ReadServers(prompt.Value)), refresh) : Task.CompletedTask;
    }

    private Task AskAddressAsync(AdapterSettings adapter, Action refresh)
    {
        var prompt = new TextPromptWindow(T("Fixed address"), adapter.Address, theme, "192.168.0.50") { Owner = owner };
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
