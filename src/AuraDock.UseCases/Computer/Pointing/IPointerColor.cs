namespace AuraDock.UseCases.Computer.Pointing;

public interface IPointerColor
{
    // In the format #RRGGBB. Empty means the pointer that comes with Windows.
    string Current { get; }
    void Set(string color);
}
