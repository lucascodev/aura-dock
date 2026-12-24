using System.IO;
using AuraDock.Desktop.Features.Files.Browser;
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

        entries.Add(new MenuEntry("Recortar", () => commands.Cut(selection), "Ctrl+X"));
        entries.Add(new MenuEntry("Copiar", () => commands.Copy(selection), "Ctrl+C"));
        entries.Add(new MenuEntry("Duplicar", () => commands.Duplicate(selection), "Ctrl+D"));
        if (single is not null)
        {
            entries.Add(new MenuEntry("Renomear…", () => commands.Rename(single), "F2"));
            entries.Add(new MenuEntry("Criar atalho", () => commands.CreateShortcut(single)));
        }
        entries.Add(new MenuEntry(selection.Count == 1 ? "Compactar em ZIP" : $"Compactar {selection.Count} itens em ZIP", () => commands.Compress(selection)));
        if (single is not null && HasExtension(single, ".zip")) entries.Add(new MenuEntry("Extrair aqui", () => commands.Extract(single)));
        entries.Add(MenuEntry.Separator);
        entries.Add(new MenuEntry("Mover para a Lixeira", () => commands.MoveToTrash(selection), "Delete"));
        entries.Add(new MenuEntry("Excluir definitivamente…", () => commands.DeletePermanently(selection), "Shift+Delete"));
        entries.Add(MenuEntry.Separator);

        if (single is not null) AddTools(entries, single);
        entries.Add(new MenuEntry("Copiar caminho", () => commands.CopyPaths(selection), "Ctrl+Shift+C"));
        if (single is not null) AddDetails(entries, single);
        return entries;
    }

    private void AddOpening(List<MenuEntry> entries, FileItemViewModel item)
    {
        entries.Add(new MenuEntry("Abrir", () => commands.Open(item), "Enter"));
        if (item.Item.IsFolder)
        {
            entries.Add(new MenuEntry("Abrir em nova janela", () => commands.OpenWindow(item.Item.FullPath)));
        }
        else
        {
            entries.Add(new MenuEntry("Visualização rápida", () => commands.QuickLook(item), "Espaço"));
            entries.Add(new MenuEntry("Abrir com…", () => commands.OpenWith(item)));
            if (ExecutableExtensions.Contains(Path.GetExtension(item.Item.Name))) entries.Add(new MenuEntry("Executar como administrador", () => commands.OpenElevated(item)));
        }
        entries.Add(MenuEntry.Separator);
    }

    private void AddTools(List<MenuEntry> entries, FileItemViewModel item)
    {
        var path = item.Item.FullPath;
        if (folder.IsShowingSearch) entries.Add(new MenuEntry("Ir para a pasta do item", () => folder.Visit(LocationPath.GetParent(path)!)));
        if (item.Item.IsFolder)
        {
            entries.Add(CreateFavoriteEntry(path));
            AddFolderTools(entries, path);
        }
        else if (commands.HasCodeEditor)
        {
            entries.Add(new MenuEntry("Abrir no VS Code", () => commands.OpenCodeEditor(path, false)));
        }
        entries.Add(new MenuEntry("Mostrar no Explorador do Windows", () => commands.ShowInExplorer(path)));
    }

    private void AddDetails(List<MenuEntry> entries, FileItemViewModel item)
    {
        var path = item.Item.FullPath;
        if (!item.Item.IsFolder) entries.Add(new MenuEntry("Copiar SHA-256", () => commands.CopyHash(item)));
        entries.Add(new MenuEntry("Informações", () => commands.ShowInformation(path, item), "Alt+Enter"));
        entries.Add(new MenuEntry("Propriedades do Windows", () => commands.ShowProperties(path)));
    }

    public void AddFolderTools(List<MenuEntry> entries, string path)
    {
        entries.Add(new MenuEntry(LocationPath.IsLinux(path) ? "Abrir no Terminal do Linux" : "Abrir no Terminal", () => commands.OpenTerminal(path)));
        if (commands.HasCodeEditor) entries.Add(new MenuEntry("Abrir no VS Code", () => commands.OpenCodeEditor(path, true)));
    }

    public MenuEntry CreateFavoriteEntry(string path) =>
        new(folder.IsFavorite(path) ? "Remover da barra lateral" : "Fixar na barra lateral", () => commands.ToggleFavorite(path));

    private static bool HasExtension(FileItemViewModel item, string extension) =>
        Path.GetExtension(item.Item.Name).Equals(extension, StringComparison.OrdinalIgnoreCase);
}
