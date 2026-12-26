using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Files.Browser;
using AuraDock.Desktop.Features.Files.Previews;
using AuraDock.Desktop.Features.Files.Renaming;
using AuraDock.Domain.Files;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Files.Tags;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Files.Changes;

namespace AuraDock.Desktop.Features.Files.Selection;

internal class FolderCommands(Window owner, IFolderHost folder, FilesServices services, Func<ShellTheme> getTheme, FilesActions actions)
{
    private const int CancelledByUser = 1223;
    private const int MostOpenedWithoutAsking = 10;

    public bool HasCodeEditor => services.Tools.HasCodeEditor;

    public void Open(FileItemViewModel item) => Run(() => folder.OpenItem(item));

    public void Open(IReadOnlyList<FileItemViewModel> items)
    {
        if (items.Count == 1)
        {
            Open(items[0]);
            return;
        }
        if (items.Count > MostOpenedWithoutAsking && !Confirmation.Ask(owner, T($"Open {items.Count} items at once?"), T("Files"))) return;
        // One by one, so that an item that cannot be opened does not stop the others.
        foreach (var item in items) OpenBeside(item);
    }

    public void OpenWindow(string path) => actions.OpenWindow(path);

    public bool HasTabs => actions.OpenTab is not null;

    public void OpenTab(string path) => actions.OpenTab?.Invoke(path);

    public void OpenWith(FileItemViewModel item) => Run(() => services.Tools.OpenWith(item.Item.FullPath));

    public void OpenElevated(FileItemViewModel item) => Run(() => services.Tools.OpenElevated(item.Item.FullPath));

    public void OpenTerminal(string folder, bool isElevated = false) => Run(() =>
    {
        // A window with administrator rights has to be another program, because this one does not have them.
        if (isElevated || !actions.TryOpenTerminal(folder)) services.Tools.OpenTerminal(folder, isElevated);
    });

    public void OpenCodeEditor(string path, bool isFolder) => Run(() => services.Tools.OpenCodeEditor(path, isFolder));

    public void ShowInExplorer(string path) => Run(() => services.Files.ShowInExplorer(path));

    public void ShowProperties(string path) => Run(() => services.Tools.ShowProperties(path));

    public void ToggleFavorite(string path) => actions.ToggleFavorite(path);

    public void QuickLook(FileItemViewModel item) => Run(() => new QuickLookWindow(item, services.Tools, getTheme()) { Owner = owner }.Show());

    public void CreateFolder() => ChangeFolder(() => services.Changes.CreateFolder(folder.CurrentPath, T("New folder")));

    public void CreateFolderWith(IReadOnlyList<FileItemViewModel> items) => WithFiles(items, async paths =>
    {
        var dialog = new TextPromptWindow(T("New folder with selection"), T("New folder"), getTheme(), T("Name")) { Owner = owner };
        if (dialog.ShowDialog() == true) await TransferAsync(() => services.Changes.MoveToNewFolderAsync(paths, folder.GetFolder(items), dialog.Value));
    });

    public void CreateTextFile() => ChangeFolder(() => services.Changes.CreateTextFile(folder.CurrentPath, T("New file")));

    public IReadOnlyList<FileItem> FindTemplates() => services.Templates.GetTemplates();

    public void CreateFromTemplate(FileItem template) => ChangeFolder(() => services.Changes.CreateFromTemplate(template.FullPath, folder.CurrentPath));

    public void OpenTemplates() => Run(() => folder.Visit(services.Templates.Prepare()));

    public void CreateShortcut(FileItemViewModel item) => Change(() => services.Changes.CreateShortcut(item.Item.FullPath, folder.GetFolder([item])));

    public void Cut(IReadOnlyList<FileItemViewModel> items) => WithFiles(items, paths => Run(() => FileClipboard.Set(paths, true)));

    public void Copy(IReadOnlyList<FileItemViewModel> items) => WithFiles(items, paths => Run(() => FileClipboard.Set(paths, false)));

    public void CopyPaths(IReadOnlyList<FileItemViewModel> items) => CopyText(string.Join(Environment.NewLine, items.Select(item => item.Item.FullPath)));

    public void CopyText(string text) => Run(() => Clipboard.SetText(text));

    public async void CopyHash(FileItemViewModel item)
    {
        folder.ShowProgress(T("Calculating SHA-256…"));
        await RunAsync(async () => Clipboard.SetText(await services.Tools.ComputeHashAsync(item.Item.FullPath)));
        folder.ShowProgress(null);
    }

    public void Duplicate(IReadOnlyList<FileItemViewModel> items) =>
        WithFiles(items, async paths =>
        {
            await TransferAsync(() => services.Changes.CopyAsync(paths, folder.GetFolder(items)));
        });

    public async void Paste()
    {
        if (!folder.AcceptsFiles) return;
        await TransferAsync(() =>
        {
            if (!FileClipboard.HasFiles) return PasteImageAsync();
            var (paths, isCut) = FileClipboard.Get();
            if (!isCut) return services.Changes.CopyAsync(paths, folder.CurrentPath);
            // Before moving, because until the end the person may copy something else.
            FileClipboard.Clear();
            return services.Changes.MoveAsync(paths, folder.CurrentPath);
        });
    }

    public async void Drop(IReadOnlyList<string> paths, string destination, bool isCopy)
    {
        if (!LocationPath.AcceptsFiles(destination)) return;
        await TransferAsync(() => isCopy ? services.Changes.CopyAsync(paths, destination) : services.Changes.MoveAsync(paths, destination));
    }

    // The window can show two folders side by side.
    public bool HasOtherSide => OtherSide is { AcceptsFiles: true };

    public void CopyToOtherSide(IReadOnlyList<FileItemViewModel> items) => SendToOtherSide(items, services.Changes.CopyAsync);

    public void MoveToOtherSide(IReadOnlyList<FileItemViewModel> items)
    {
        if (OtherSide is { } other && !LocationPath.Same(other.CurrentPath, folder.GetFolder(items))) SendToOtherSide(items, services.Changes.MoveAsync);
    }

    public void MoveToTrash(IReadOnlyList<FileItemViewModel> items) =>
        WithFiles(items, async paths => await TransferAsync(() => services.Changes.MoveToTrashAsync(paths)));

    public void DeletePermanently(IReadOnlyList<FileItemViewModel> items) =>
        WithFiles(items, async paths => await TransferAsync(() => services.Transfer.DeletePermanentlyAsync(paths)));

    public void ToggleTag(IReadOnlyList<FileItemViewModel> items, TagColor tag) => WithFiles(items, paths => services.Tags.Toggle(paths, tag));

    public ChangeKind? LastChange => services.History.Last;

    public async void Undo()
    {
        if (LastChange is not null) await ChangeAsync(T("Undoing…"), services.History.UndoAsync);
    }

    public void Rename(IReadOnlyList<FileItemViewModel> items)
    {
        var changeable = items.Where(item => item.CanChange).ToList();
        if (changeable.Count == 1) RenameOne(changeable[0]);
        else if (changeable.Count > 1) RenameSeveral(changeable);
    }

    private void RenameOne(FileItemViewModel item)
    {
        var dialog = new TextPromptWindow(T("Rename"), item.Name, getTheme(), T("New name")) { Owner = owner };
        if (dialog.ShowDialog() == true) Change(() => services.Renaming.Rename(item.Item, dialog.Value + item.HiddenExtension));
    }

    private async void RenameSeveral(List<FileItemViewModel> items) => await RunAsync(async () =>
    {
        // A folder of the network may take a while to answer.
        var names = await Task.Run(() => services.Renaming.ReadNames(items.Select(item => item.Item).ToList()));
        var dialog = new RenameWindow(items, names, getTheme()) { Owner = owner };
        if (dialog.ShowDialog() == true) await ChangeAsync(T("Renaming…"), () => Task.Run(() => services.Renaming.Rename(dialog.Plan)));
    });

    public void Compress(IReadOnlyList<FileItemViewModel> items) =>
        WithFiles(items, async paths => await ChangeAsync(T("Compressing…"), () => services.Changes.CompressAsync(paths, folder.GetFolder(items))));

    public bool CanExtract(FileItemViewModel item) => !item.Item.IsFolder && services.Transfer.CanExtract(item.Item.Name);

    public async void Extract(FileItemViewModel item) =>
        await ChangeAsync(T("Extracting…"), () => services.Changes.ExtractAsync(item.Item.FullPath, folder.GetFolder([item])));

    public void ShowInformation(string path, FileItemViewModel? item)
    {
        if (!LocationPath.AcceptsFiles(path)) return;
        // Measuring a whole drive or distribution would take minutes, and Windows already knows the answer.
        if (item is { Item.IsLocation: true })
        {
            ShowProperties(path);
            return;
        }
        Run(() => new FileInfoWindow(path, item?.Icon ?? folder.FolderIcon, services.Tools, getTheme()) { Owner = owner }.Show());
    }

    public void ShowInformation(IReadOnlyList<FileItemViewModel> items)
    {
        if (items.Count == 1)
        {
            ShowInformation(items[0].Item.FullPath, items[0]);
            return;
        }
        var files = items.Where(item => item.CanChange).Select(item => item.Item).ToList();
        if (files.Count > 0) Run(() => new SelectionInfoWindow(files, folder.FolderIcon, services.Tools, getTheme()) { Owner = owner }.Show());
    }

    // The folder in use stays on the screen.
    private void OpenBeside(FileItemViewModel item)
    {
        if (item.Item.IsFolder && HasTabs) OpenTab(item.Item.FullPath);
        else Open(item);
    }

    private async Task PasteImageAsync()
    {
        if (!ClipboardImage.IsAvailable) return;
        var destination = folder.CurrentPath;
        if (await ClipboardImage.ReadPngAsync() is { } png) await Task.Run(() => services.Changes.CreateImage(destination, png, DateTime.Now));
    }

    // Drives, computers and shares can be selected, but must never be moved or deleted.
    private static void WithFiles(IReadOnlyList<FileItemViewModel> items, Action<List<string>> action)
    {
        var paths = items.Where(item => item.CanChange).Select(item => item.Item.FullPath).ToList();
        if (paths.Count > 0) action(paths);
    }

    private IFolderHost? OtherSide => actions.FindOtherSide?.Invoke();

    private void SendToOtherSide(IReadOnlyList<FileItemViewModel> items, Func<IReadOnlyList<string>, string, Task> send)
    {
        if (OtherSide is not { AcceptsFiles: true } other) return;
        var destination = other.CurrentPath;
        WithFiles(items, async paths => await TransferAsync(() => send(paths, destination)));
    }

    // What changes in one side is often in the other too.
    private void Refresh()
    {
        folder.Refresh();
        OtherSide?.Refresh();
    }

    private void ChangeFolder(Action action)
    {
        if (folder.AcceptsFiles) Change(action);
    }

    private void Change(Action action)
    {
        Run(action);
        Refresh();
    }

    // The progress has a window of its own, and the person can keep using this one.
    private async Task TransferAsync(Func<Task> action)
    {
        await RunAsync(action);
        Refresh();
    }

    private async Task ChangeAsync(string progress, Func<Task> action)
    {
        folder.ShowProgress(progress);
        await RunAsync(action);
        folder.ShowProgress(null);
        Refresh();
    }

    protected void Run(Action action)
    {
        try
        {
            action();
        }
        catch (Exception exception) when (IsExpected(exception))
        {
            ShowError(exception);
        }
    }

    protected async Task RunAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (Exception exception) when (IsExpected(exception))
        {
            ShowError(exception);
        }
    }

    private void ShowError(Exception exception)
    {
        if (exception is Win32Exception { NativeErrorCode: CancelledByUser }) return;
        MessageBox.Show(owner, exception.Message, T("Files"));
    }

    private static bool IsExpected(Exception exception) =>
        exception is IOException or UnauthorizedAccessException or ExternalException or ArgumentException or NotSupportedException;
}
