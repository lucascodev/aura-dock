using System.IO;
using System.Windows;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Files.Locations;
using AuraDock.UseCases.Files.Transfer;

namespace AuraDock.Desktop.Features.Preferences.Storage;

internal sealed class FolderRows(IPersonalFolders folders, IFileTransfer transfer, Window owner)
{
    private static readonly (string Text, PersonalFolder Folder)[] Personal =
    [
        (T("Documents"), PersonalFolder.Documents),
        ("Downloads", PersonalFolder.Downloads),
        (T("Pictures"), PersonalFolder.Pictures),
        (T("Videos"), PersonalFolder.Videos),
        (T("Music", "folder"), PersonalFolder.Music),
        (T("Desktop"), PersonalFolder.Desktop)
    ];

    public IReadOnlyList<PreferenceRow> CreatePersonal() =>
    [
        new HeadingRow(T("Where your folders are")),
        new LiveRows(T("Documents, Downloads and other folders"), refresh => ReadAsync(Personal, refresh))
    ];

    public PreferenceRow CreateCaptures() => new LiveRows(T("Recordings folder"), refresh => ReadAsync([(T("Recordings folder"), PersonalFolder.Captures)], refresh));

    private async Task<IReadOnlyList<PreferenceRow>> ReadAsync((string Text, PersonalFolder Folder)[] items, Action refresh)
    {
        var paths = await Task.Run(() => items.Select(item => (item.Text, item.Folder, Path: folders.GetPath(item.Folder))).ToList());
        return paths.Where(item => item.Path.Length > 0).Select(item => (PreferenceRow)new ActionRow(item.Text, T("Move"), () => ChangeAsync(item.Text, item.Folder, item.Path, refresh), item.Path)).ToList();
    }

    private async Task ChangeAsync(string name, PersonalFolder folder, string current, Action refresh)
    {
        if (FilePicker.ChooseFolder(owner, T($"New folder: {name}"), Path.GetDirectoryName(current)) is not { } target) return;
        var others = Enum.GetValues<PersonalFolder>().Where(other => other != folder).Select(folders.GetPath).Where(path => path.Length > 0);
        if (FolderRelocation.FindProblem(current, target, Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), others) is { } problem) throw new InvalidOperationException(problem);

        var content = await Task.Run(() => folders.GetContent(current));
        var answer = MessageBoxResult.No;
        if (content.Count > 0)
        {
            answer = MessageBox.Show(owner, T($"Also move the {content.Count} items that are in {current}?\n\nYes: moves everything to {target}.\nNo: only what is saved from now on goes there."), name, MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.Cancel);
            if (answer == MessageBoxResult.Cancel) return;
        }
        await Task.Run(() => folders.SetPath(folder, target));
        refresh();
        if (answer == MessageBoxResult.Yes) await Task.Run(() => transfer.Move(content, target));
    }
}
