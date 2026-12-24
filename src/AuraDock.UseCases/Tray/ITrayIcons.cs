using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Tray;

public interface ITrayIcons : IDisposable
{
    // Raised outside the interface thread.
    event Action? Changed;
    IReadOnlyList<TrayIcon> GetAll();
    void Start();
    // The place on the screen, in pixels, is where the app opens its menu or panel.
    void Click(string key, TrayClick click, ScreenRect place);
}
