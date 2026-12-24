using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Computer.Switches;

namespace AuraDock.Desktop.Features.Preferences.Storage;

internal sealed class StoragePage(StorageServices services, PageContext page) : IPreferencePage
{
    private static readonly (string Text, int Days)[] CleanupIntervals = [(T("Every day"), 1), (T("Every week"), 7), (T("Every month"), 30), (T("When space is low"), 0)];
    private static readonly int[] KeptDays = [0, 1, 14, 30, 60];
    private readonly FolderRows folders = new(services.Folders, services.Transfer, page.Owner);

    public PreferencePage Create() => new(T("Storage"), "\uEDA2", "#64748B", CreateRows) { CreateView = () => new StorageView(services, page.System, page.Navigation, page.Owner) };

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        new HeadingRow(T("Automatic cleaning")),
        page.CreateSwitch(T("Clean automatically"), WindowsSwitch.StorageCleanup, T("Done by Windows, at the interval below.")),
        page.CreateSwitch(T("Delete temporary files"), WindowsSwitch.TemporaryFilesCleanup),
        new ChoiceRow(T("When to clean"), () => CreateNumbers(WindowsNumber.CleanupInterval, CleanupIntervals)),
        new ChoiceRow(T("Empty from the Trash what has been there for more than"), () => CreateNumbers(WindowsNumber.TrashDays, KeptDays.Select(days => (FormatDays(days), days)))),
        new ChoiceRow(T("Delete from Downloads what has not been opened for more than"), () => CreateNumbers(WindowsNumber.DownloadDays, KeptDays.Select(days => (FormatDays(days), days))), T("Careful: these files do not go to the Trash.")),
        ..folders.CreatePersonal(),
        new HeadingRow(T("More options")),
        page.Link(T("Where to install Store apps"), "savelocations")
    ];

    private List<ChoiceItem> CreateNumbers(WindowsNumber option, IEnumerable<(string Text, int Value)> choices)
    {
        var current = services.Schedule.Get(option);
        return choices.Select(choice => new ChoiceItem(choice.Text, choice.Value == current, () => Task.Run(() => services.Schedule.Set(option, choice.Value)))).ToList();
    }

    private static string FormatDays(int days) => days switch
    {
        0 => T("Never"),
        1 => T("1 day"),
        _ => T($"{days} days")
    };
}
