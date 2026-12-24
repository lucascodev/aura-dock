using AuraDock.Desktop.Features.Files.Selection;
using AuraDock.Desktop.Features.Menus;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Files;

namespace AuraDock.Desktop.Features.Files.Browser;

internal sealed class FilesMenu(FilesViewModel viewModel, FilesCommands commands)
{
    private readonly SelectionMenu selectionMenu = new(viewModel, commands);

    public IReadOnlyList<MenuEntry> Create(IReadOnlyList<FileItemViewModel> selection)
    {
        if (selection.Count == 0) return CreateForFolder();
        if (selection.All(item => item.CanChange)) return selectionMenu.Create(selection);
        return CreateForLocation(selection[0].Item.FullPath, selection[0].Item.Kind is ItemKind.NetworkDrive ? PlaceKind.NetworkDrive : PlaceKind.Favorite);
    }

    public IReadOnlyList<MenuEntry> CreateForPlace(Place place) => CreateForLocation(place.Path, place.Kind);

    public IReadOnlyList<MenuEntry> CreateTools(Action editAddress, Action selectAll, Action invertSelection)
    {
        var path = viewModel.CurrentPath;
        var entries = new List<MenuEntry>
        {
            new("Nova janela", () => commands.OpenWindow(path), "Ctrl+N"),
            new("Ir para um caminho…", editAddress, "Ctrl+L"),
            MenuEntry.Separator,
            new("Conectar a servidor…", commands.ConnectToServer, "Ctrl+K"),
            new("Mapear unidade de rede…", commands.MapDrive),
            MenuEntry.Separator,
            new("Mostrar arquivos ocultos", () => viewModel.ShowsHidden = !viewModel.ShowsHidden, viewModel.ShowsHidden ? "Ativo" : "Ctrl+H"),
            new("Selecionar tudo", selectAll, "Ctrl+A"),
            new("Inverter seleção", invertSelection),
            MenuEntry.Separator
        };
        if (viewModel.AcceptsFiles)
        {
            selectionMenu.AddFolderTools(entries, path);
            entries.Add(new MenuEntry("Abrir no Terminal como administrador", () => commands.OpenTerminal(path, true)));
        }
        entries.Add(new MenuEntry("Abrir no Explorador do Windows", () => commands.ShowInExplorer(path)));
        return entries;
    }

    private List<MenuEntry> CreateForFolder()
    {
        var path = viewModel.CurrentPath;
        var entries = new List<MenuEntry>();
        if (viewModel.AcceptsFiles)
        {
            entries.Add(new MenuEntry("Nova pasta", commands.CreateFolder, "Ctrl+Shift+N"));
            entries.Add(new MenuEntry("Novo arquivo de texto", commands.CreateTextFile));
            if (FileClipboard.HasFiles) entries.Add(new MenuEntry("Colar", commands.Paste, "Ctrl+V"));
            entries.Add(MenuEntry.Separator);
            entries.Add(selectionMenu.CreateFavoriteEntry(path));
            selectionMenu.AddFolderTools(entries, path);
        }
        if (path == LocationPath.Network)
        {
            entries.Add(new MenuEntry("Conectar a servidor…", commands.ConnectToServer, "Ctrl+K"));
            entries.Add(new MenuEntry("Mapear unidade de rede…", commands.MapDrive));
        }
        entries.Add(new MenuEntry("Atualizar", viewModel.Load, "F5"));
        entries.Add(new MenuEntry("Mostrar no Explorador do Windows", () => commands.ShowInExplorer(path)));
        if (viewModel.AcceptsFiles)
        {
            entries.Add(MenuEntry.Separator);
            entries.Add(new MenuEntry("Informações da pasta", () => commands.ShowInformation(path, null)));
        }
        return entries;
    }

    private List<MenuEntry> CreateForLocation(string path, PlaceKind kind)
    {
        var entries = new List<MenuEntry>
        {
            new("Abrir", () => viewModel.Visit(path)),
            new("Abrir em nova janela", () => commands.OpenWindow(path))
        };
        if (LocationPath.AcceptsFiles(path)) selectionMenu.AddFolderTools(entries, path);
        entries.Add(MenuEntry.Separator);
        if (!LocationPath.IsVirtual(path))
        {
            entries.Add(selectionMenu.CreateFavoriteEntry(path));
            entries.Add(new MenuEntry("Copiar caminho", () => commands.CopyText(path)));
        }
        if (kind == PlaceKind.RemovableDrive) entries.Add(new MenuEntry("Ejetar", () => commands.Eject(path)));
        if (kind == PlaceKind.NetworkDrive) entries.Add(new MenuEntry("Desconectar unidade", () => commands.DisconnectDrive(path)));
        if (kind == PlaceKind.Network)
        {
            entries.Add(new MenuEntry("Conectar a servidor…", commands.ConnectToServer, "Ctrl+K"));
            entries.Add(new MenuEntry("Mapear unidade de rede…", commands.MapDrive));
        }
        entries.Add(new MenuEntry("Mostrar no Explorador do Windows", () => commands.ShowInExplorer(path)));
        if (LocationPath.AcceptsFiles(path)) entries.Add(new MenuEntry("Propriedades", () => commands.ShowProperties(path)));
        return entries;
    }
}
