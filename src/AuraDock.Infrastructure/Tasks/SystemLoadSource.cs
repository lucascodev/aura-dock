using AuraDock.Infrastructure.Computer.Machine;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Tasks;

namespace AuraDock.Infrastructure.Tasks;

public sealed class SystemLoadSource : ISystemLoadSource
{
    private long previousIdle;
    private long previousTotal;

    public SystemLoad Read()
    {
        var (total, available) = PhysicalMemory.Read();
        return new SystemLoad(ReadCpu(), total - available, total);
    }

    private double ReadCpu()
    {
        if (!Kernel32.GetSystemTimes(out var idle, out var kernel, out var user)) return 0;
        // Kernel time already includes idle time.
        var total = kernel + user;
        var idleDelta = idle - previousIdle;
        var totalDelta = total - previousTotal;
        var isFirst = previousTotal == 0;
        previousIdle = idle;
        previousTotal = total;
        return isFirst || totalDelta <= 0 ? 0 : Math.Clamp(100.0 * (totalDelta - idleDelta) / totalDelta, 0, 100);
    }
}
