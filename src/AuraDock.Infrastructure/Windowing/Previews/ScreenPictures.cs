using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Windowing.Previews;

namespace AuraDock.Infrastructure.Windowing.Previews;

public sealed class ScreenPictures : IScreenPictures
{
    public void WaitForScreen() => ScreenCapture.WaitForScreen();
    public WindowPicture? TryRead(ScreenRect area) => ScreenCapture.TryRead(area);
}
