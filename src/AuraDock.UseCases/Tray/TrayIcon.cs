using AuraDock.UseCases.Icons.Processing;

namespace AuraDock.UseCases.Tray;

public sealed record TrayIcon(string Key, string ProcessName, string ToolTip, IconPixels? Image);
