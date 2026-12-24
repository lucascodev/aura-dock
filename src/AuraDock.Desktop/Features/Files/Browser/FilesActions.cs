using System.Windows;
using AuraDock.Desktop.Features.Files.Selection;
using AuraDock.Desktop.Features.Menus;

namespace AuraDock.Desktop.Features.Files.Browser;

internal sealed record FilesActions(
    Action<IReadOnlyList<MenuEntry>, Point> ShowMenu,
    Action<string> ToggleFavorite,
    Action<string> OpenWindow,
    Func<string, bool> TryOpenTerminal,
    // Only the file manager has tabs. The desktop does not.
    Action<string>? OpenTab = null,
    // The other folder, when the window shows two.
    Func<IFolderHost?>? FindOtherSide = null);
