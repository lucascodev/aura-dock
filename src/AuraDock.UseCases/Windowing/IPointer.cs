namespace AuraDock.UseCases.Windowing;

public interface IPointer
{
    (int X, int Y) Position { get; }
    bool IsPressed { get; }
}
