namespace AuraDock.UseCases.Computer.Display;

public interface IDisplayModes
{
    DisplayMode GetCurrent();
    IReadOnlyList<DisplayMode> GetAll();
    // The change is temporary until Keep is called, so a mode that shows nothing can be undone.
    bool Try(DisplayMode mode);
    void Keep(DisplayMode mode);
    void Revert();
}
