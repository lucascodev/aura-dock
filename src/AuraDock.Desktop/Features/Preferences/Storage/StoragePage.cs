using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Switches;

namespace AuraDock.Desktop.Features.Preferences.Storage;

internal sealed class StoragePage(StorageServices services, PageContext page) : IPreferencePage
{
    private static readonly (string Text, int Days)[] CleanupIntervals = [("Todo dia", 1), ("Toda semana", 7), ("Todo mês", 30), ("Com pouco espaço", 0)];
    private static readonly int[] KeptDays = [0, 1, 14, 30, 60];
    private readonly FolderRows folders = new(services.Folders, services.Transfer, page.Owner);

    public PreferencePage Create() => new("Armazenamento", "\uEDA2", "#64748B", CreateRows) { CreateView = () => new StorageView(services, page.System, page.Navigation, page.Owner) };

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        new HeadingRow("Limpeza automática"),
        page.CreateSwitch("Limpar sozinho", WindowsSwitch.StorageCleanup, "Feita pelo Windows, no intervalo abaixo."),
        page.CreateSwitch("Apagar arquivos temporários", WindowsSwitch.TemporaryFilesCleanup),
        new ChoiceRow("Quando limpar", () => CreateNumbers(WindowsNumber.CleanupInterval, CleanupIntervals)),
        new ChoiceRow("Esvaziar da Lixeira o que está lá há mais de", () => CreateNumbers(WindowsNumber.TrashDays, KeptDays.Select(days => (FormatDays(days), days)))),
        new ChoiceRow("Apagar de Downloads o que não é aberto há mais de", () => CreateNumbers(WindowsNumber.DownloadDays, KeptDays.Select(days => (FormatDays(days), days))), "Cuidado: esses arquivos não passam pela Lixeira."),
        ..folders.CreatePersonal(),
        new HeadingRow("Mais opções"),
        page.Link("Onde instalar apps da Store", "savelocations")
    ];

    private List<ChoiceItem> CreateNumbers(WindowsNumber option, IEnumerable<(string Text, int Value)> choices)
    {
        var current = services.Schedule.Get(option);
        return choices.Select(choice => new ChoiceItem(choice.Text, choice.Value == current, () => Task.Run(() => services.Schedule.Set(option, choice.Value)))).ToList();
    }

    private static string FormatDays(int days) => days switch
    {
        0 => "Nunca",
        1 => "1 dia",
        _ => $"{days} dias"
    };
}
