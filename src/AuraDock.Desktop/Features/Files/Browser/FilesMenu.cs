using AuraDock.Desktop.Features.Files.Selection;
using AuraDock.Desktop.Features.Menus;
using AuraDock.Domain.Files;
using AuraDock.Domain.Files.Drives;
using AuraDock.Domain.Files.Places;

namespace AuraDock.Desktop.Features.Files.Browser;

internal sealed class FilesMenu(FilesViewModel viewModel, FilesCommands commands)
{
    private readonly SelectionMenu selectionMenu = new(viewModel, commands);

    public IReadOnlyList<MenuEntry> Create(IReadOnlyList<FileItemViewModel> selection, Action showTemplates)
    {
        if (selection.Count == 0) return CreateForFolder(showTemplates);
        if (selection.All(item => item.CanChange)) return selectionMenu.Create(selection);
        var first = selection[0].Item;
        // With several selected, it would not be clear which of them is going to be formatted.
        var options = selection.Count == 1 ? commands.GetDriveOptions(first.FullPath) : DriveOptions.None;
        return CreateForLocation(first.FullPath, first.Kind is ItemKind.NetworkDrive ? PlaceKind.NetworkDrive : PlaceKind.Favorite, options);
    }

    public IReadOnlyList<MenuEntry> CreateForTemplates() => TemplateMenu.Create(commands);

    public IReadOnlyList<MenuEntry> CreateForPlace(Place place) => CreateForLocation(place.Path, place.Kind, commands.GetDriveOptions(place.Path));

    public IReadOnlyList<MenuEntry> CreateTools(IReadOnlyList<MenuEntry> tabs, IReadOnlyList<MenuEntry> panels, Action editAddress, IReadOnlyList<MenuEntry> selecting)
    {
        var path = viewModel.CurrentPath;
        List<MenuEntry> entries =
        [
            .. tabs,
            new(T("New window"), () => commands.OpenWindow(path), "Ctrl+N"),
            new(T("Go to a path…"), editAddress, "Ctrl+L"),
            MenuEntry.Separator,
            .. panels,
            MenuEntry.Separator,
            new(T("Connect to server…"), commands.ConnectToServer, "Ctrl+K"),
            new(T("Map network drive…"), commands.MapDrive),
            MenuEntry.Separator,
            new(T("Show hidden files"), () => viewModel.ShowsHidden = !viewModel.ShowsHidden, viewModel.ShowsHidden ? T("Active") : "Ctrl+H"),
            .. selecting,
            MenuEntry.Separator
        ];
        if (viewModel.AcceptsFiles)
        {
            selectionMenu.AddFolderTools(entries, path);
            entries.Add(new MenuEntry(T("Open in Terminal as administrator"), () => commands.OpenTerminal(path, true)));
        }
        if (!LocationPath.IsTag(path)) entries.Add(new MenuEntry(T("Open in Windows Explorer"), () => commands.ShowInExplorer(path)));
        return entries;
    }

    public IReadOnlyList<MenuEntry> CreateSizeEntries()
    {
        if (viewModel.IsMeasuringFolders) return [new MenuEntry(T("Stop calculating the folders"), viewModel.StopMeasuringFolders)];
        return viewModel.HasFolders ? [new MenuEntry(T("Calculate the size of the folders"), viewModel.MeasureFolders)] : [];
    }

    private List<MenuEntry> CreateForFolder(Action showTemplates)
    {
        var path = viewModel.CurrentPath;
        var entries = new List<MenuEntry>();
        if (viewModel.AcceptsFiles)
        {
            entries.Add(new MenuEntry(T("New folder"), commands.CreateFolder, "Ctrl+Shift+N"));
            entries.Add(new MenuEntry(T("New text file"), commands.CreateTextFile));
            entries.Add(TemplateMenu.CreateEntry(showTemplates));
            PasteEntry.Add(entries, commands);
            UndoEntry.Add(entries, commands);
            entries.Add(MenuEntry.Separator);
            entries.Add(selectionMenu.CreateFavoriteEntry(path));
            selectionMenu.AddFolderTools(entries, path);
        }
        if (path == LocationPath.Network)
        {
            entries.Add(new MenuEntry(T("Connect to server…"), commands.ConnectToServer, "Ctrl+K"));
            entries.Add(new MenuEntry(T("Map network drive…"), commands.MapDrive));
        }
        entries.Add(new MenuEntry(T("Refresh"), viewModel.Reload, "F5"));
        if (!LocationPath.IsTag(path)) entries.Add(new MenuEntry(T("Show in Windows Explorer"), () => commands.ShowInExplorer(path)));
        if (viewModel.AcceptsFiles)
        {
            entries.Add(MenuEntry.Separator);
            entries.AddRange(CreateSizeEntries());
            entries.Add(new MenuEntry(T("Folder information"), () => commands.ShowInformation(path, null)));
        }
        return entries;
    }

    private List<MenuEntry> CreateForLocation(string path, PlaceKind kind, DriveOptions options)
    {
        var entries = new List<MenuEntry>
        {
            new(T("Open"), () => viewModel.Visit(path)),
            new(T("Open in new tab"), () => commands.OpenTab(path)),
            new(T("Open in new window"), () => commands.OpenWindow(path))
        };
        if (LocationPath.AcceptsFiles(path)) selectionMenu.AddFolderTools(entries, path);
        if (kind != PlaceKind.Tag) entries.Add(MenuEntry.Separator);
        if (!LocationPath.IsVirtual(path))
        {
            entries.Add(selectionMenu.CreateFavoriteEntry(path));
            entries.Add(new MenuEntry(T("Copy path"), () => commands.CopyText(path)));
        }
        if (options.HasAny) AddDriveOptions(entries, path, options);
        if (kind == PlaceKind.NetworkDrive) entries.Add(new MenuEntry(T("Disconnect drive"), () => commands.DisconnectDrive(path)));
        if (kind == PlaceKind.Network)
        {
            entries.Add(new MenuEntry(T("Connect to server…"), commands.ConnectToServer, "Ctrl+K"));
            entries.Add(new MenuEntry(T("Map network drive…"), commands.MapDrive));
        }
        if (kind != PlaceKind.Tag) entries.Add(new MenuEntry(T("Show in Windows Explorer"), () => commands.ShowInExplorer(path)));
        if (LocationPath.AcceptsFiles(path)) entries.Add(new MenuEntry(T("Properties"), () => commands.ShowProperties(path)));
        return entries;
    }

    private void AddDriveOptions(List<MenuEntry> entries, string drive, DriveOptions options)
    {
        entries.Add(MenuEntry.Separator);
        if (options.CanRename) entries.Add(new MenuEntry(T("Rename…"), () => commands.RenameDrive(drive)));
        if (options.CanFormat) entries.Add(new MenuEntry(T("Format…"), () => commands.FormatDrive(drive)));
        if (options.CanEject) entries.Add(new MenuEntry(T("Eject"), () => commands.Eject(drive)));
        entries.Add(MenuEntry.Separator);
    }
}
