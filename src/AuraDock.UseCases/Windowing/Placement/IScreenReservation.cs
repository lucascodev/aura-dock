namespace AuraDock.UseCases.Windowing.Placement;

// A strip of the screen that maximized windows leave free.
public interface IScreenReservation : IDisposable
{
    // Returns whether the free area changed.
    bool Reserve(ScreenEdge edge, int thickness);
    bool IsHonored(out string freeArea);
    void Renew();
}
