using AuraDock.UseCases.Windowing.Placement;

namespace AuraDock.Infrastructure.Windowing.Placement;

public sealed class ScreenReservations : IScreenReservations
{
    public IScreenReservation Create(nint window) => new ScreenReservation(window);
}
