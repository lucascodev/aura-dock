using System.Windows.Controls.Primitives;
using AuraDock.UseCases.Common.Formatting;
using AuraDock.UseCases.Tasks;

namespace AuraDock.Desktop.Features.Tasks;

internal sealed class LoadGraphs : UniformGrid
{
    private readonly LoadGraph processor = new("Processador", 100);
    private readonly LoadGraph memory = new("Memória", 100);
    private readonly LoadGraph graphics = new("Placa de vídeo", 100);
    private readonly LoadGraph network = new("Internet", null);

    public LoadGraphs()
    {
        Rows = 1;
        foreach (var graph in new[] { processor, memory, graphics, network }) Children.Add(graph);
    }

    public void Show(SystemLoad system, GraphicsLoad? card, NetworkRate rate)
    {
        processor.Add(system.CpuPercent, $"{system.CpuPercent:0}%", $"{Environment.ProcessorCount} threads");
        memory.Add(system.MemoryPercent, $"{system.MemoryPercent:0}%", $"{FileSizeFormatter.Format(system.UsedMemory)} de {FileSizeFormatter.Format(system.TotalMemory)}");
        if (card is null) graphics.Add(0, "Indisponível", "O Windows não informou o uso");
        else graphics.Add(card.Percent, $"{card.Percent:0}%", $"{card.Name}, {FileSizeFormatter.Format(card.UsedMemory)} em uso");
        network.Add(rate.ReceivedPerSecond + rate.SentPerSecond, $"↓ {FileSizeFormatter.FormatRate(rate.ReceivedPerSecond)}", $"↑ {FileSizeFormatter.FormatRate(rate.SentPerSecond)}, {rate.Adapter}");
    }
}
