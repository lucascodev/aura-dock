using System.ComponentModel;
using System.Windows.Media;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Tasks;

namespace AuraDock.Desktop.Features.Tasks;

internal sealed class TaskRowViewModel(TaskGroup group) : INotifyPropertyChanged
{
    private ImageSource? icon;

    public event PropertyChangedEventHandler? PropertyChanged;

    public TaskGroup Group { get; private set; } = group;
    public string Title => Group.ProcessIds.Count > 1 ? $"{Group.Title} ({Group.ProcessIds.Count})" : Group.Title;
    public string ProcessName => Group.ProcessName;
    public string Cpu => $"{Group.CpuPercent:0.0}%";
    public string Memory => FileSizeFormatter.Format(Group.MemoryBytes);

    public ImageSource? Icon
    {
        get => icon;
        set
        {
            icon = value;
            Notify(nameof(Icon));
        }
    }

    public void Update(TaskGroup updated)
    {
        Group = updated;
        Notify(null);
    }

    private void Notify(string? property) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
}
