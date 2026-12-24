using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Layout;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Storage.Cleaning;

namespace AuraDock.Desktop.Features.Preferences.Storage;

internal sealed class LeftoversView : StackPanel
{
    private const int MaximumRows = 40;
    private static readonly TimeSpan Idle = TimeSpan.FromDays(60);

    private readonly StorageServices services;
    private readonly Window owner;
    private readonly RowCard card = new();
    private readonly HashSet<string> selected = new(StringComparer.OrdinalIgnoreCase);
    private IReadOnlyList<ProjectLeftover> found = [];
    private CancellationTokenSource? searching;

    public LeftoversView(StorageServices services, Window owner)
    {
        this.services = services;
        this.owner = owner;
        Children.Add(card);
        ShowStart(T("node_modules, .next, bin, obj, .venv and other folders that the commands of the project create again. The code is not touched."));
        Unloaded += (_, _) => searching?.Cancel();
    }

    private void ShowStart(string note)
    {
        var usual = services.Leftovers.GetUsualFolders();
        var buttons = new WrapPanel { Margin = new Thickness(0, 10, 0, -6) };
        if (usual.Count > 0) buttons.Children.Add(PillButton.Create(T($"Search {string.Join(", ", usual.Take(3))}"), () => _ = SearchAsync(usual), true));
        buttons.Children.Add(PillButton.Create(T("Choose folder"), ChooseFolder));
        card.Children.Clear();
        card.Children.Add(SettingRow.Create(T("Project folders that can be created again"), note, null, buttons));
    }

    private void ChooseFolder()
    {
        if (FilePicker.ChooseFolder(owner, T("Folder of the projects")) is { } folder) _ = SearchAsync([folder]);
    }

    private async Task SearchAsync(IReadOnlyList<string> roots)
    {
        searching?.Cancel();
        var current = searching = new CancellationTokenSource();
        card.Children.Clear();
        card.Children.Add(Spinner.CreateLine(T("Searching the projects…")));
        try
        {
            if (!await PreferenceGuard.TryAsync(async () => found = await services.Leftovers.FindAsync(roots, current.Token), this)) found = [];
        }
        catch (OperationCanceledException)
        {
            return;
        }
        if (current != searching) return;
        // Projects still in use would only have to be built again.
        selected.Clear();
        selected.UnionWith(found.Where(item => DateTime.Now - item.LastChange > Idle).Select(item => item.Path));
        if (found.Count == 0) ShowStart(T("Nothing found in these folders."));
        else ShowFound();
    }

    private void ShowFound()
    {
        card.Children.Clear();
        var clean = StorageParts.CreatePill("", () => _ = CleanAsync(), true);
        var header = SettingRow.Create(
            T($"{FileSizeFormatter.Format(found.Sum(item => item.Bytes))} in {found.Count} folders"),
            T("The ones from projects idle for more than 60 days are already checked."),
            StorageParts.CreateSide(StorageParts.CreatePill(T("Close"), () => ShowStart(T("The code is not touched."))), clean),
            null);
        card.Children.Add(header);
        foreach (var item in found.Take(MaximumRows)) card.Children.Add(CreateRow(item, UpdateButton));
        if (found.Count > MaximumRows) card.Children.Add(StorageParts.CreateNote(T($"{found.Count - MaximumRows} smaller folders more.")));
        UpdateButton();

        void UpdateButton()
        {
            clean.Content = T($"Delete {FileSizeFormatter.Format(GetSelected().Sum(item => item.Bytes))}");
            clean.IsEnabled = GetSelected().Any();
        }
    }

    // Only what is on screen may be deleted.
    private IEnumerable<ProjectLeftover> GetSelected() => found.Take(MaximumRows).Where(item => selected.Contains(item.Path));

    private Border CreateRow(ProjectLeftover item, Action changed)
    {
        var toggle = new CheckBox { Style = (Style)Application.Current.FindResource("Switch"), IsChecked = selected.Contains(item.Path) };
        toggle.Click += (_, _) =>
        {
            if (toggle.IsChecked == true) selected.Add(item.Path);
            else selected.Remove(item.Path);
            changed();
        };
        var size = new TextBlock { Text = FileSizeFormatter.Format(item.Bytes), FontWeight = FontWeights.SemiBold };
        return SettingRow.Create($"{item.Project} / {item.Name}", T($"Project changed on {RegionalDisplay.Current.FormatDate(item.LastChange)}\n{item.Path}"), StorageParts.CreateSide(size, toggle), null);
    }

    private async Task CleanAsync()
    {
        var items = GetSelected().ToList();
        var list = string.Join("\n", items.Take(12).Select(item => $"• {item.Path}"));
        var more = items.Count > 12 ? T($"\n• and {items.Count - 12} more") : "";
        var question = T($"Delete {items.Count} folders for good, {FileSizeFormatter.Format(items.Sum(item => item.Bytes))}?\n\n{list}{more}\n\nThey do not go to the Trash. Close the open projects first. To use one again, run its install or build.");
        if (!Confirmation.Ask(owner, question, T("Project folders"), true)) return;

        long freed = 0;
        var incomplete = 0;
        foreach (var item in items)
        {
            card.Children.Clear();
            card.Children.Add(Spinner.CreateLine(T($"Deleting {item.Project} / {item.Name}…")));
            var kept = 0;
            if (!await PreferenceGuard.TryAsync(async () => kept = await services.Leftovers.DeleteAsync(item), this) || kept > 0) incomplete++;
            else freed += item.Bytes;
        }
        ShowStart(incomplete == 0
            ? T($"{FileSizeFormatter.Format(freed)} freed.")
            : T($"{FileSizeFormatter.Format(freed)} freed. {incomplete} folders had files in use and were left in part: close their editor and server and search again."));
    }
}
