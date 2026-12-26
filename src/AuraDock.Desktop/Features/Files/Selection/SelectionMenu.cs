using System.IO;
using AuraDock.Desktop.Features.Files.Browser;
using AuraDock.Desktop.Features.Files.Tags;
using AuraDock.Desktop.Features.Menus;
using AuraDock.Domain.Files.Places;

namespace AuraDock.Desktop.Features.Files.Selection;

internal sealed class SelectionMenu(IFolderHost folder, FolderCommands commands)
{
    private static readonly HashSet<string> ExecutableExtensions = new(StringComparer.OrdinalIgnoreCase) { ".exe", ".msi", ".bat", ".cmd" };

    public IReadOnlyList<MenuEntry> Create(IReadOnlyList<FileItemViewModel> selection)
    {
        var entries = new List<MenuEntry>();
        var single = selection.Count == 1 ? selection[0] : null;
        if (single is not null) AddOpening(entries, single);
        else entries.AddRange([new MenuEntry(T($"Open {selection.Count} items"), () => commands.Open(selection), "Enter"), MenuEntry.Separator]);

        entries.Add(new MenuEntry(T("Cut"), () => commands.Cut(selection), "Ctrl+X"));
        entries.Add(new MenuEntry(T("Copy"), () => commands.Copy(selection), "Ctrl+C"));
        entries.Add(new MenuEntry(T("Duplicate"), () => commands.Duplicate(selection), "Ctrl+D"));
        if (commands.HasOtherSide)
        {
            entries.Add(new MenuEntry(T("Copy to the other side"), () => commands.CopyToOtherSide(selection), "Shift+F5"));
            entries.Add(new MenuEntry(T("Move to the other side"), () => commands.MoveToOtherSide(selection), "Shift+F6"));
        }
        entries.Add(new MenuEntry(T("New folder with selection…"), () => commands.CreateFolderWith(selection), "Ctrl+Alt+N"));
        entries.Add(new MenuEntry(selection.Count == 1 ? T("Rename…") : T($"Rename {selection.Count} items…"), () => commands.Rename(selection), "F2"));
        if (single is not null) entries.Add(new MenuEntry(T("Create shortcut"), () => commands.CreateShortcut(single)));
        entries.Add(new MenuEntry(selection.Count == 1 ? T("Compress to ZIP") : T($"Compress {selection.Count} items to ZIP"), () => commands.Compress(selection)));
        if (single is not null && HasExtension(single, ".zip")) entries.Add(new MenuEntry(T("Extract here"), () => commands.Extract(single)));
        entries.Add(MenuEntry.Separator);
        entries.Add(new MenuEntry(T("Move to Trash"), () => commands.MoveToTrash(selection), "Delete"));
        entries.Add(new MenuEntry(T("Delete permanently…"), () => commands.DeletePermanently(selection), "Shift+Delete"));
        entries.Add(MenuEntry.Separator);

        entries.Add(TagEntry.Create(selection, commands));
        entries.Add(MenuEntry.Separator);
        if (single is not null) AddTools(entries, single);
        entries.Add(new MenuEntry(T("Copy path"), () => commands.CopyPaths(selection), "Ctrl+Shift+C"));
        if (single is { Item.IsFolder: false }) entries.Add(new MenuEntry(T("Copy SHA-256"), () => commands.CopyHash(single)));
        entries.Add(new MenuEntry(T("Information"), () => commands.ShowInformation(selection), "Alt+Enter"));
        if (single is not null) entries.Add(new MenuEntry(T("Windows properties"), () => commands.ShowProperties(single.Item.FullPath)));
        return entries;
    }

    private void AddOpening(List<MenuEntry> entries, FileItemViewModel item)
    {
        entries.Add(new MenuEntry(T("Open"), () => commands.Open(item), "Enter"));
        if (item.Item.IsFolder)
        {
            if (commands.HasTabs) entries.Add(new MenuEntry(T("Open in new tab"), () => commands.OpenTab(item.Item.FullPath)));
            entries.Add(new MenuEntry(T("Open in new window"), () => commands.OpenWindow(item.Item.FullPath)));
        }
        else
        {
            entries.Add(new MenuEntry(T("Quick look"), () => commands.QuickLook(item), T("Space")));
            entries.Add(new MenuEntry(T("Open with…"), () => commands.OpenWith(item)));
            if (ExecutableExtensions.Contains(Path.GetExtension(item.Item.Name))) entries.Add(new MenuEntry(T("Run as administrator"), () => commands.OpenElevated(item)));
        }
        entries.Add(MenuEntry.Separator);
    }

    private void AddTools(List<MenuEntry> entries, FileItemViewModel item)
    {
        var path = item.Item.FullPath;
        if (folder.IsShowingSearch || LocationPath.IsCollection(folder.CurrentPath)) entries.Add(new MenuEntry(T("Go to the folder of the item"), () => folder.Visit(LocationPath.GetParent(path)!)));
        if (item.Item.IsFolder)
        {
            entries.Add(CreateFavoriteEntry(path));
            AddFolderTools(entries, path);
        }
        else if (commands.HasCodeEditor)
        {
            entries.Add(new MenuEntry(T("Open in VS Code"), () => commands.OpenCodeEditor(path, false)));
        }
        entries.Add(new MenuEntry(T("Show in Windows Explorer"), () => commands.ShowInExplorer(path)));
    }

    public void AddFolderTools(List<MenuEntry> entries, string path)
    {
        entries.Add(new MenuEntry(LocationPath.IsLinux(path) ? T("Open in the Linux terminal") : T("Open in Terminal"), () => commands.OpenTerminal(path)));
        if (commands.HasCodeEditor) entries.Add(new MenuEntry(T("Open in VS Code"), () => commands.OpenCodeEditor(path, true)));
    }

    public MenuEntry CreateFavoriteEntry(string path) =>
        new(folder.IsFavorite(path) ? T("Remove from sidebar") : T("Pin to sidebar"), () => commands.ToggleFavorite(path));

    private static bool HasExtension(FileItemViewModel item, string extension) =>
        Path.GetExtension(item.Item.Name).Equals(extension, StringComparison.OrdinalIgnoreCase);
}
