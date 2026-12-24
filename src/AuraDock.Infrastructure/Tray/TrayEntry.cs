using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Icons.Processing;

namespace AuraDock.Infrastructure.Tray;

internal sealed class TrayEntry
{
    public required string Key { get; init; }
    public required uint Window { get; set; }
    public required uint Id { get; set; }
    public required string ProcessName { get; init; }
    public Guid Identifier { get; init; }
    public uint Callback { get; set; }
    public uint Version { get; set; }
    public string ToolTip { get; set; } = "";
    public bool IsHidden { get; set; }
    public IconPixels? Image { get; set; }
    public ScreenRect? Place { get; set; }
}
