using AuraDock.Desktop.Features.Menus;
using AuraDock.UseCases.Files.Changes;

namespace AuraDock.Desktop.Features.Files.Selection;

internal static class UndoEntry
{
    public static void Add(List<MenuEntry> entries, FolderCommands commands)
    {
        if (commands.LastChange is { } kind) entries.Add(new MenuEntry(GetText(kind), commands.Undo, "Ctrl+Z"));
    }

    private static string GetText(ChangeKind kind) => kind switch
    {
        ChangeKind.Rename => T("Undo rename"),
        ChangeKind.Copy => T("Undo copy"),
        ChangeKind.Move => T("Undo move"),
        ChangeKind.Gather => T("Undo new folder with selection"),
        ChangeKind.Trash => T("Undo move to Trash"),
        _ => T("Undo new item")
    };
}
