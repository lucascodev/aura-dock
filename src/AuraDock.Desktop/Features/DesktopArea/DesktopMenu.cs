using AuraDock.Desktop.Features.Files.Browser;
using AuraDock.Desktop.Features.Files.Selection;
using AuraDock.Desktop.Features.Menus;
using AuraDock.Desktop.Features.ThemeEditing;
using AuraDock.Domain.DesktopArea.Grid;

namespace AuraDock.Desktop.Features.DesktopArea;

internal sealed class DesktopMenu(DesktopViewModel viewModel, FolderCommands commands, DesktopActions actions)
{
    private readonly SelectionMenu selectionMenu = new(viewModel, commands);

    public IReadOnlyList<MenuEntry> CreateForFiles(IReadOnlyList<FileItemViewModel> files) => selectionMenu.Create(files);

    public IReadOnlyList<MenuEntry> CreateForStack(DesktopEntryViewModel stack) =>
    [
        new(stack.IsExpanded ? "Fechar pilha" : "Abrir pilha", () => viewModel.ToggleStack(stack)),
        new("Desligar pilhas", ToggleStacks)
    ];

    public IReadOnlyList<MenuEntry> CreateForDesktop(Action showOrders, Action showWidgets)
    {
        var entries = new List<MenuEntry>
        {
            new("Nova pasta", commands.CreateFolder, "Ctrl+Shift+N"),
            new("Novo arquivo de texto", commands.CreateTextFile)
        };
        if (FileClipboard.HasFiles) entries.Add(new MenuEntry("Colar", commands.Paste, "Ctrl+V"));
        entries.Add(MenuEntry.Separator);
        if (viewModel.Settings.ShowWidgets) entries.Add(new MenuEntry("Adicionar widget…", showWidgets));
        entries.Add(new MenuEntry("Usar pilhas", ToggleStacks, viewModel.Settings.UseStacks ? "Ativo" : ""));
        entries.Add(new MenuEntry("Organizar por…", showOrders, GetOrderName(viewModel.Settings.Order)));
        entries.Add(MenuEntry.Separator);
        entries.Add(new MenuEntry("Abrir em Arquivos", () => commands.OpenWindow(viewModel.CurrentPath)));
        entries.Add(new MenuEntry("Abrir no Terminal", () => commands.OpenTerminal(viewModel.CurrentPath)));
        entries.Add(new MenuEntry("Atualizar", viewModel.Refresh, "F5"));
        entries.Add(MenuEntry.Separator);
        entries.Add(new MenuEntry("Alterar papel de parede…", actions.OpenWallpapers));
        entries.Add(new MenuEntry("Configurações de tela…", () => actions.OpenWindowsSettings("display")));
        entries.Add(new MenuEntry("Personalizar área de trabalho", () => actions.OpenSettings(SettingsPage.Desktop)));
        return entries;
    }

    public IReadOnlyList<MenuEntry> CreateForOrder() =>
        Enum.GetValues<DesktopOrder>().Select(order => new MenuEntry(
            GetOrderName(order),
            () => actions.EditSettings(settings => settings with { Order = order }),
            viewModel.Settings.Order == order ? "Atual" : "")).ToList();

    private void ToggleStacks() => actions.EditSettings(settings => settings with { UseStacks = !settings.UseStacks });

    private static string GetOrderName(DesktopOrder order) => order switch
    {
        DesktopOrder.Name => "Nome",
        DesktopOrder.Type => "Tipo",
        DesktopOrder.Modified => "Data",
        DesktopOrder.Size => "Tamanho",
        _ => "Livre"
    };
}
