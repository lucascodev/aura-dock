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
        new(stack.IsExpanded ? T("Close stack") : T("Open stack"), () => viewModel.ToggleStack(stack)),
        new(T("Turn off stacks"), ToggleStacks)
    ];

    public IReadOnlyList<MenuEntry> CreateForDesktop(Action showTemplates, Action showOrders, Action showWidgets)
    {
        var entries = new List<MenuEntry>
        {
            new(T("New folder"), commands.CreateFolder, "Ctrl+Shift+N"),
            new(T("New text file"), commands.CreateTextFile),
            TemplateMenu.CreateEntry(showTemplates)
        };
        if (FileClipboard.HasFiles) entries.Add(new MenuEntry(T("Paste"), commands.Paste, "Ctrl+V"));
        UndoEntry.Add(entries, commands);
        entries.Add(MenuEntry.Separator);
        if (viewModel.Settings.ShowWidgets) entries.Add(new MenuEntry(T("Add widget…"), showWidgets));
        entries.Add(new MenuEntry(T("Use stacks"), ToggleStacks, viewModel.Settings.UseStacks ? T("Active") : ""));
        entries.Add(new MenuEntry(T("Sort by…"), showOrders, GetOrderName(viewModel.Settings.Order)));
        entries.Add(MenuEntry.Separator);
        entries.Add(new MenuEntry(T("Open in Files"), () => commands.OpenWindow(viewModel.CurrentPath)));
        entries.Add(new MenuEntry(T("Open in Terminal"), () => commands.OpenTerminal(viewModel.CurrentPath)));
        entries.Add(new MenuEntry(T("Refresh"), viewModel.Refresh, "F5"));
        entries.Add(MenuEntry.Separator);
        entries.Add(new MenuEntry(T("Change wallpaper…"), actions.OpenWallpapers));
        entries.Add(new MenuEntry(T("Display settings…"), () => actions.OpenWindowsSettings("display")));
        entries.Add(new MenuEntry(T("Customize desktop"), () => actions.OpenSettings(SettingsPage.Desktop)));
        entries.Add(new MenuEntry(T("Customize theme"), () => actions.OpenSettings(SettingsPage.Theme)));
        return entries;
    }

    public IReadOnlyList<MenuEntry> CreateForTemplates() => TemplateMenu.Create(commands);

    public IReadOnlyList<MenuEntry> CreateForOrder() =>
        Enum.GetValues<DesktopOrder>().Select(order => new MenuEntry(
            GetOrderName(order),
            () => actions.EditSettings(settings => settings with { Order = order }),
            viewModel.Settings.Order == order ? T("Current") : "")).ToList();

    private void ToggleStacks() => actions.EditSettings(settings => settings with { UseStacks = !settings.UseStacks });

    private static string GetOrderName(DesktopOrder order) => order switch
    {
        DesktopOrder.Name => T("Name"),
        DesktopOrder.Type => T("Type"),
        DesktopOrder.Modified => T("Date"),
        DesktopOrder.Size => T("Size"),
        _ => T("Free")
    };
}
