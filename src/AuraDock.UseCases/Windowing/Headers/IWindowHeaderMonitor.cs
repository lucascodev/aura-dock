namespace AuraDock.UseCases.Windowing.Headers;

public interface IWindowHeaderMonitor : IDisposable
{
    event Action<nint>? Changed;
    event Action<nint>? ActiveWindowChanged;
    void Watch(IReadOnlySet<uint> processIds);
}
