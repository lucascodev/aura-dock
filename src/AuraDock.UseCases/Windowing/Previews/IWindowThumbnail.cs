using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Windowing.Previews;

public interface IWindowThumbnail : IDisposable
{
    void Place(ScreenRect bounds, double opacity);
}
