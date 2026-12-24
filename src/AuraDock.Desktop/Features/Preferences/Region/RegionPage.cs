using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Region;

namespace AuraDock.Desktop.Features.Preferences.Region;

internal sealed class RegionPage(IRegionalFormats formats, PageContext page) : IPreferencePage
{
    private readonly RegionRows region = new(formats, page.Theme, page.Owner);

    public PreferencePage Create() => new("Data, hora e idioma", "\uE823", "#FF9F0A", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        ..region.Create(),
        new HeadingRow("Mais opções"),
        new InformationRow("Idioma do Windows", System.Globalization.CultureInfo.InstalledUICulture.NativeName),
        page.Link("Acertar o relógio pela internet", "dateandtime"),
        page.Link("Idioma e região", "regionlanguage"),
        page.Link("Digitação por voz", "speech")
    ];
}
