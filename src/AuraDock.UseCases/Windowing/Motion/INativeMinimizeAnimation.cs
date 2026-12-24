namespace AuraDock.UseCases.Windowing.Motion;

public interface INativeMinimizeAnimation : IDisposable
{
    void SetSuspended(bool suspended);
}
