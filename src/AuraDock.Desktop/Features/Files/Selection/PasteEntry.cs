using AuraDock.Desktop.Features.Menus;

namespace AuraDock.Desktop.Features.Files.Selection;

internal static class PasteEntry
{
    public static void Add(List<MenuEntry> entries, FolderCommands commands)
    {
        if (FileClipboard.HasFiles) entries.Add(new MenuEntry(T("Paste"), commands.Paste, "Ctrl+V"));
        else if (ClipboardImage.IsAvailable) entries.Add(new MenuEntry(T("Paste the image as a file"), commands.Paste, "Ctrl+V"));
    }
}
