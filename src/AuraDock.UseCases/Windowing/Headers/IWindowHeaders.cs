using AuraDock.Domain.Windowing.Headers;

namespace AuraDock.UseCases.Windowing.Headers;

public interface IWindowHeaders
{
    IReadOnlyList<WindowHeader> GetAll();
    WindowHeader? Find(nint handle);
    HeaderColorSample? SampleColor(WindowHeader header);
    void Paint(nint handle, string color);
    void RestorePaint(nint handle);
    void PlaceOver(nint overlay, WindowHeader header);
    void KeepInFront(nint overlay, nint window);
    void Activate(WindowHeader header);
    void Press(WindowHeader header, HeaderZone zone);
}
