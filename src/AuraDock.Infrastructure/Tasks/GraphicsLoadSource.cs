using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native.Processes;
using AuraDock.UseCases.Tasks;

namespace AuraDock.Infrastructure.Tasks;

public sealed class GraphicsLoadSource : IGraphicsLoadSource
{
    private const string EnginePath = @"\GPU Engine(*)\Utilization Percentage";
    private const string MemoryPath = @"\GPU Adapter Memory(*)\Dedicated Usage";
    private const string EngineTypeMarker = "engtype_";

    private readonly string name = GraphicsAdapters.GetNames().FirstOrDefault() ?? T("Graphics card");
    private readonly nint query;
    private readonly nint engineCounter;
    private readonly nint memoryCounter;
    private readonly bool isAvailable;

    public GraphicsLoadSource()
    {
        isAvailable = Pdh.PdhOpenQueryW(null, 0, out query) == 0
            && Pdh.PdhAddEnglishCounterW(query, EnginePath, 0, out engineCounter) == 0
            && Pdh.PdhAddEnglishCounterW(query, MemoryPath, 0, out memoryCounter) == 0;
    }

    public GraphicsLoad? Read()
    {
        if (!isAvailable || Pdh.PdhCollectQueryData(query) != 0) return null;
        // Each process reports every engine, so the busiest engine type represents the card.
        var percent = ReadItems(engineCounter)
            .GroupBy(item => item.Name[(item.Name.IndexOf(EngineTypeMarker, StringComparison.Ordinal) + 1)..])
            .Select(group => group.Sum(item => item.Value))
            .DefaultIfEmpty(0)
            .Max();
        var memory = ReadItems(memoryCounter).Sum(item => item.Value);
        return new GraphicsLoad(name, Math.Clamp(percent, 0, 100), (long)memory);
    }

    private static List<(string Name, double Value)> ReadItems(nint counter)
    {
        uint size = 0;
        if (Pdh.PdhGetFormattedCounterArrayW(counter, Pdh.DoubleFormat | Pdh.NoCapFormat, ref size, out _, 0) != Pdh.MoreData) return [];
        var buffer = Marshal.AllocHGlobal((int)size);
        try
        {
            if (Pdh.PdhGetFormattedCounterArrayW(counter, Pdh.DoubleFormat | Pdh.NoCapFormat, ref size, out var count, buffer) != 0) return [];
            var items = new List<(string, double)>((int)count);
            for (var i = 0; i < count; i++)
            {
                var item = Marshal.PtrToStructure<PdhCounterItem>(buffer + (i * Marshal.SizeOf<PdhCounterItem>()));
                if (item.Status is 0 or 1) items.Add((Marshal.PtrToStringUni(item.Name) ?? "", item.Value));
            }
            return items;
        }
        finally
        {
            Marshal.FreeHGlobal(buffer);
        }
    }
}
