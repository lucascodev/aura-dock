namespace AuraDock.Desktop.Common.Controls;

// Touchpads and precise wheels send many small turns, which only count once they add up to a notch.
internal sealed class WheelSteps
{
    private const int Notch = 120;

    private int pending;

    public int Add(int delta)
    {
        if (Math.Sign(delta) != Math.Sign(pending)) pending = 0;
        pending += delta;
        var steps = pending / Notch;
        pending %= Notch;
        return steps;
    }
}
