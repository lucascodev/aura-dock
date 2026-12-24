using System.IO;
using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Controls;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Layout;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Storage.Analysis;

namespace AuraDock.Desktop.Features.Preferences.Storage;

internal sealed class DuplicatesView : StackPanel
{
    private readonly StorageServices services;
    private readonly PreferenceNavigation navigation;
    private readonly Window owner;
    private readonly RowCard card = new();
    private IReadOnlyList<DuplicateGroup> groups = [];
    private CancellationTokenSource? searching;

    public DuplicatesView(StorageServices services, PreferenceNavigation navigation, Window owner)
    {
        this.services = services;
        this.navigation = navigation;
        this.owner = owner;
        Children.Add(card);
        ShowStart(T("Compares the content of files larger than 5 MB, even with different names."));
        Unloaded += (_, _) => searching?.Cancel();
    }

    private void ShowStart(string note)
    {
        var buttons = new WrapPanel { Margin = new Thickness(0, 10, 0, -6) };
        buttons.Children.Add(PillButton.Create(T("Search my folder"), () => _ = SearchAsync(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)), true));
        buttons.Children.Add(PillButton.Create(T("Choose folder"), ChooseFolder));
        card.Children.Clear();
        card.Children.Add(SettingRow.Create(T("Duplicate files"), note, null, buttons));
    }

    private void ChooseFolder()
    {
        if (FilePicker.ChooseFolder(owner, T("Where to look for duplicates")) is { } folder) _ = SearchAsync(folder);
    }

    private async Task SearchAsync(string root)
    {
        searching?.Cancel();
        var current = searching = new CancellationTokenSource();
        card.Children.Clear();
        card.Children.Add(Spinner.CreateLine(T("Comparing files… It may take a few minutes.")));
        try
        {
            if (!await PreferenceGuard.TryAsync(async () => groups = await services.Duplicates.FindAsync(root, current.Token), this)) groups = [];
        }
        catch (OperationCanceledException)
        {
            return;
        }
        if (current == searching) Render();
    }

    private void Render()
    {
        if (groups.Count == 0)
        {
            ShowStart(T("No duplicate files."));
            return;
        }
        card.Children.Clear();
        card.Children.Add(SettingRow.Create(T($"{FileSizeFormatter.Format(groups.Sum(group => group.WastedBytes))} in copies"), T("The first of each group is the oldest. The trash can moves the copy to the Windows Recycle Bin."), StorageParts.CreatePill(T("Close"), () => ShowStart("")), null));
        foreach (var group in groups) card.Children.Add(CreateGroup(group));
    }

    private Border CreateGroup(DuplicateGroup group)
    {
        var files = new StackPanel { Margin = new Thickness(0, 6, 0, 0) };
        foreach (var file in group.Files) files.Children.Add(CreateFile(group, file, file == group.Files[0]));
        return SettingRow.Create(group.Files[0].Name, T($"{group.Files.Count} identical, {FileSizeFormatter.Format(group.Bytes)} each"), null, files);
    }

    private DockPanel CreateFile(DuplicateGroup group, LargeFile file, bool isOriginal)
    {
        var folder = Path.GetDirectoryName(file.Path) ?? file.Path;
        var show = StorageParts.CreateTool("\uE838", T("Show in Files"), () => navigation.OpenFolder(folder));
        var actions = isOriginal
            ? StorageParts.CreateSide(show)
            : StorageParts.CreateSide(show, StorageParts.CreateTool("\uE74D", T("Move this copy to the Trash"), () => _ = DiscardAsync(group, file)));
        DockPanel.SetDock(actions, System.Windows.Controls.Dock.Right);
        var line = new DockPanel();
        line.Children.Add(actions);
        line.Children.Add(new TextBlock
        {
            Text = $"{(isOriginal ? T("Oldest: ") : "")}{file.Path}",
            ToolTip = T($"{file.Path}\nModified on {RegionalDisplay.Current.FormatMoment(file.ModifiedAt)}"),
            FontSize = 12,
            Opacity = 0.75,
            TextTrimming = TextTrimming.CharacterEllipsis,
            VerticalAlignment = VerticalAlignment.Center
        });
        return line;
    }

    private async Task DiscardAsync(DuplicateGroup group, LargeFile file)
    {
        if (!File.Exists(group.Files[0].Path))
        {
            MessageBox.Show(owner, T("The oldest file is no longer in its place. Search again before removing copies."), T("Duplicate files"));
            return;
        }
        if (!await PreferenceGuard.TryAsync(() => Task.Run(() => services.Trash.MoveToTrash(file.Path)), this)) return;
        groups = groups
            .Select(other => other == group ? other with { Files = other.Files.Where(copy => copy != file).ToList() } : other)
            .Where(other => other.Files.Count > 1)
            .ToList();
        Render();
    }
}
