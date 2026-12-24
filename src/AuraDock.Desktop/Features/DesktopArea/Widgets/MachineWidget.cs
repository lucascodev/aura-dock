using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Common.Popups;
using AuraDock.Desktop.Features.Tasks;
using AuraDock.UseCases.Common.Formatting;

namespace AuraDock.Desktop.Features.DesktopArea.Widgets;

internal sealed class MachineWidget : StackPanel, IDesktopWidget
{
    private readonly MachineLoadSources load;
    private readonly MeterRow processor;
    private readonly MeterRow memory;
    private readonly MeterRow graphics;
    private readonly TextBlock network = new() { FontSize = 12, Opacity = 0.75 };

    public MachineWidget(MachineLoadSources load, PopupBrushes brushes)
    {
        this.load = load;
        processor = new MeterRow(T("Processor"), brushes);
        memory = new MeterRow(T("Memory"), brushes);
        graphics = new MeterRow(T("Graphics card"), brushes);
        Children.Add(processor);
        Children.Add(memory);
        Children.Add(graphics);
        Children.Add(network);
    }

    public async Task UpdateAsync()
    {
        var (system, card, rate) = await Task.Run(() => (load.System.Read(), load.Graphics.Read(), load.Network.Read()));
        processor.Show(system.CpuPercent, $"{system.CpuPercent:0}%");
        memory.Show(system.MemoryPercent, T($"{FileSizeFormatter.Format(system.UsedMemory)} of {FileSizeFormatter.Format(system.TotalMemory)}"));
        graphics.Visibility = card is null ? Visibility.Collapsed : Visibility.Visible;
        if (card is not null) graphics.Show(card.Percent, $"{card.Percent:0}%");
        network.Text = $"↓ {FileSizeFormatter.FormatRate(rate.ReceivedPerSecond)}    ↑ {FileSizeFormatter.FormatRate(rate.SentPerSecond)}";
    }
}
