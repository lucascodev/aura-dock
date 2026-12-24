using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Connectivity.Radios;

namespace AuraDock.Desktop.Features.Preferences.Connectivity;

internal sealed class NetworkPage(ConnectionServices services, PageContext page) : IPreferencePage
{
    private readonly AdapterRows adapters = new(services.Adapters, page.Theme, page.Owner);
    private readonly ConnectionRows connections = new(services, page.OpenWindows, page.Theme, page.Owner);

    public PreferencePage Create() => new(T("Network and Bluetooth"), "\uE774", "#30B0C7", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows()
    {
        var rows = new List<PreferenceRow>
        {
            CreateRadio("Wi-Fi", RadioType.Wireless),
            CreateRadio("Bluetooth", RadioType.Bluetooth)
        };
        if (services.Details.Read() is { } details)
        {
            rows.AddRange(
            [
                new HeadingRow(T("Current connection")),
                new InformationRow(T("Adapter"), details.Adapter),
                new InformationRow(T("IP address"), details.Address),
                new InformationRow(T("Router"), details.Gateway),
                new InformationRow("DNS", details.Dns),
                new InformationRow(T("Physical address (MAC)"), details.PhysicalAddress),
                new InformationRow(T("Link speed"), $"{details.BitsPerSecond / 1_000_000:N0} Mb/s")
            ]);
        }
        rows.AddRange(adapters.Create());
        rows.AddRange(connections.Create());
        rows.AddRange(
        [
            new HeadingRow(T("More options")),
            page.Link(T("Network sharing and discovery"), "network-advancedsettings")
        ]);
        return rows;
    }

    private SwitchRow CreateRadio(string label, RadioType type) => new(
        label,
        async () => (await services.Radios.GetAsync()).FirstOrDefault(radio => radio.Type == type)?.IsOn,
        value => services.Radios.SetAsync(type, value));
}
