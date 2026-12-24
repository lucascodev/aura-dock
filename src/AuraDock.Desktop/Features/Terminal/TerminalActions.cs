using System.Windows;
using AuraDock.Desktop.Features.Menus;

namespace AuraDock.Desktop.Features.Terminal;

internal sealed record TerminalActions(
    Action<IReadOnlyList<MenuEntry>, Point> ShowMenu,
    Action<string> OpenFolder,
    Action<string> OpenAddress,
    Action OpenSettings,
    Action<string, string> Notify);
