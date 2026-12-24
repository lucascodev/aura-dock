using System.Windows.Controls.Primitives;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Tasks;

namespace AuraDock.Desktop.Features.Tasks;

internal sealed class LoadGraphs : UniformGrid
{
    private readonly LoadGraph processor = new(T("Processor"), 100);
    private readonly LoadGraph memory = new(T("Memory"), 100);
    private readonly LoadGraph graphics = new(T("Graphics card"), 100);
    private readonly LoadGraph network = new("Internet", null);

    public LoadGraphs()
    {
        Rows = 1;
        foreach (var graph in new[] { processor, memory, graphics, network }) Children.Add(graph);
    }

    public void Show(SystemLoad system, GraphicsLoad? card, NetworkRate rate)
    {
        processor.Add(system.CpuPercent, $"{system.CpuPercent:0}%", $"{Environment.ProcessorCount} threads");
        memory.Add(system.MemoryPercent, $"{system.MemoryPercent:0}%", T($"{FileSizeFormatter.Format(system.UsedMemory)} of {FileSizeFormatter.Format(system.TotalMemory)}"));
        if (card is null) graphics.Add(0, T("Unavailable"), T("Windows did not report the usage"));
        else graphics.Add(card.Percent, $"{card.Percent:0}%", T($"{card.Name}, {FileSizeFormatter.Format(card.UsedMemory)} in use"));
        network.Add(rate.ReceivedPerSecond + rate.SentPerSecond, $"↓ {FileSizeFormatter.FormatRate(rate.ReceivedPerSecond)}", $"↑ {FileSizeFormatter.FormatRate(rate.SentPerSecond)}, {rate.Adapter}");
    }
}
