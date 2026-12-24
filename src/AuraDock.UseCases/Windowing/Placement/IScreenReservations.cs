namespace AuraDock.UseCases.Windowing.Placement;

public interface IScreenReservations
{
    IScreenReservation Create(nint window);
}
