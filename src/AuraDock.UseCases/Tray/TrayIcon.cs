using AuraDock.UseCases.Icons.Processing;

namespace AuraDock.UseCases.Tray;

public sealed record TrayIcon(string Key, string ProcessName, string ToolTip, IconPixels? Image)
{
    // Windows puts its own sound and network there, next to the ones of the apps.
    public bool IsNetworkOrSound { get; init; }
}
