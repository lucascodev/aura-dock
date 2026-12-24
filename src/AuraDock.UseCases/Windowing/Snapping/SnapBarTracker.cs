namespace AuraDock.UseCases.Windowing.Snapping;

// Follows the pointer during a drag to tell when the bar of snap layouts opens and shrinks the window.
public sealed class SnapBarTracker
{
    private const int OpenDistance = 48;
    private const int CloseDistance = 240;
    private const int MinimumRise = 4;

    private int lowest;

    public bool IsOpen { get; private set; }

    public void Begin(int position)
    {
        lowest = position;
        IsOpen = false;
    }

    // A header may already be near the top edge, so only rising to the bar opens it.
    public void Move(int position)
    {
        lowest = Math.Max(lowest, position);
        if (IsOpen) IsOpen = position < CloseDistance;
        else IsOpen = position < OpenDistance && lowest - position >= MinimumRise;
    }
}
