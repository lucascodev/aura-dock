using System.ComponentModel;
using AuraDock.Desktop.Features.Files.Browser;
using AuraDock.Domain.DesktopArea.Grid;

namespace AuraDock.Desktop.Features.DesktopArea;

internal sealed class DesktopEntryViewModel(DesktopGroup group, IReadOnlyList<FileItemViewModel> files, DesktopGrid grid, double iconSize, double labelHeight, bool isExpanded) : INotifyPropertyChanged
{
    private GridCell cell;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Key => group.Key;
    public bool IsStack => group.IsStack;
    public bool IsExpanded { get; } = isExpanded;
    public IReadOnlyList<FileItemViewModel> Files { get; } = files;
    public FileItemViewModel? File => IsStack ? null : Files[0];
    public FileItemViewModel Front => Files[0];
    public FileItemViewModel? Middle => IsStack && Files.Count > 1 ? Files[1] : null;
    public FileItemViewModel? Back => IsStack && Files.Count > 2 ? Files[2] : null;
    public string Label => IsStack ? $"{group.Name} ({Files.Count})" : Files[0].Name;
    public string ToolTip => IsStack ? (IsExpanded ? T("Click to close the stack") : T("Click to open the stack")) : Files[0].Name;
    public double IconSize { get; } = iconSize;
    public double LabelHeight { get; } = labelHeight;
    public double CellWidth => grid.CellWidth;
    public double CellHeight => grid.CellHeight;
    public double Left => grid.GetPosition(cell).Left;
    public double Top => grid.GetPosition(cell).Top;

    public GridCell Cell
    {
        get => cell;
        set
        {
            cell = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Left)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Top)));
        }
    }
}
