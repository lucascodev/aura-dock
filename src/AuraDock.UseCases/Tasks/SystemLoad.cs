namespace AuraDock.UseCases.Tasks;

public sealed record SystemLoad(double CpuPercent, long UsedMemory, long TotalMemory)
{
    public double MemoryPercent => TotalMemory == 0 ? 0 : 100.0 * UsedMemory / TotalMemory;
}
