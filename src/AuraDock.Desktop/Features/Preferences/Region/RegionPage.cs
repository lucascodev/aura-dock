using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Region;

namespace AuraDock.Desktop.Features.Preferences.Region;

internal sealed class RegionPage(IRegionalFormats formats, PageContext page) : IPreferencePage
{
    private readonly RegionRows region = new(formats, page.Theme, page.Owner);

    public PreferencePage Create() => new(T("Date, time and language"), "\uE823", "#FF9F0A", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        ..region.Create(),
        new HeadingRow(T("More options")),
        new InformationRow(T("Windows language"), System.Globalization.CultureInfo.InstalledUICulture.NativeName),
        page.Link(T("Set the clock from the internet"), "dateandtime"),
        page.Link(T("Language and region"), "regionlanguage"),
        page.Link(T("Voice typing"), "speech")
    ];
}
