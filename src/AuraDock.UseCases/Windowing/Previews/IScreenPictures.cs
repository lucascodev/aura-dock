using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Windowing.Previews;

public interface IScreenPictures
{
    // Waits until what was just placed on the screen is really there.
    void WaitForScreen();
    WindowPicture? TryRead(ScreenRect area);
}
