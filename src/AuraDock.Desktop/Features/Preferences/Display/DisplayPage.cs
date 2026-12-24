using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Display;
using AuraDock.UseCases.Computer.ScreenColors;

namespace AuraDock.Desktop.Features.Preferences.Display;

internal sealed class DisplayPage(DisplayServices services, ScreenColorControl colors, PageContext page) : IPreferencePage
{
    private const int MaximumResolutions = 10;
    private readonly MonitorRows monitors = new(services.Monitors, page.Theme);
    private readonly NightRows night = new(colors);

    public PreferencePage Create() => new("Tela", "\uE7F4", "#0A84FF", CreateRows);

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        new SliderRow("Brilho", 0, 100, "%", () => Percent.From(services.Brightness.GetLevel()), value => services.Brightness.SetLevel(value / 100), "Aparece quando o monitor aceita o controle pelo cabo."),
        new ChoiceRow("Resolução", CreateResolutions, "Você tem 15 segundos para confirmar. Sem resposta, volta à anterior."),
        new ChoiceRow("Taxa de atualização", CreateFrequencies),
        new LiveRows("Escala, HDR, monitor principal e posição dos monitores", monitors.ReadAsync),
        ..night.Create(),
        new HeadingRow("Mais opções"),
        page.Link("Luz noturna do Windows", "nightlight")
    ];

    private List<ChoiceItem> CreateResolutions()
    {
        var current = services.Modes.GetCurrent();
        var modes = services.Modes.GetAll();
        var sizes = modes.Select(mode => (mode.Width, mode.Height)).Distinct().Take(MaximumResolutions).ToList();
        if (!sizes.Contains((current.Width, current.Height))) sizes.Add((current.Width, current.Height));
        return sizes.Select(size => new ChoiceItem(
            $"{size.Width} × {size.Height}",
            size == (current.Width, current.Height),
            () => ChangeDisplayAsync(FindClosest(modes, size, current.Frequency)))).ToList();
    }

    private List<ChoiceItem> CreateFrequencies()
    {
        var current = services.Modes.GetCurrent();
        return services.Modes.GetAll()
            .Where(mode => (mode.Width, mode.Height) == (current.Width, current.Height))
            .Select(mode => new ChoiceItem($"{mode.Frequency} Hz", mode == current, () => ChangeDisplayAsync(mode)))
            .ToList();
    }

    private static DisplayMode FindClosest(IReadOnlyList<DisplayMode> modes, (int Width, int Height) size, int frequency) =>
        modes.Where(mode => (mode.Width, mode.Height) == size).MinBy(mode => Math.Abs(mode.Frequency - frequency)) ?? new DisplayMode(size.Width, size.Height, frequency);

    private Task ChangeDisplayAsync(DisplayMode mode)
    {
        if (mode == services.Modes.GetCurrent()) return Task.CompletedTask;
        if (!services.Modes.Try(mode)) throw new InvalidOperationException("O monitor não aceitou esta configuração.");
        var isConfirmed = new DisplayConfirmationWindow(page.Theme).ShowDialog() == true;
        if (isConfirmed) services.Modes.Keep(mode);
        else services.Modes.Revert();
        return Task.CompletedTask;
    }
}
