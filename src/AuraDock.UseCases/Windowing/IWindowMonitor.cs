namespace AuraDock.UseCases.Windowing;

public interface IWindowMonitor : IDisposable
{
    event Action? Changed;
    event Action<nint>? Minimizing;
    event Action<nint>? MoveStarted;
    event Action? MoveEnded;
}
