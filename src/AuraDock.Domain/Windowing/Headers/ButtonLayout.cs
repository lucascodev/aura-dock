namespace AuraDock.Domain.Windowing.Headers;

// Distances at 100% scale: from the right edge to the center of the close button, between buttons, and from the top.
public sealed record ButtonLayout(double CloseFromRight, double Spacing, double CenterFromTop)
{
    private const int ButtonCount = 3;
    private const double DotAreaHeight = 20;

    public ScreenRect GetBounds(ScreenRect window, double scale)
    {
        var right = window.Right - ((CloseFromRight - (Spacing / 2)) * scale);
        var width = Spacing * ButtonCount * scale;
        var top = window.Top + ((CenterFromTop - (DotAreaHeight / 2)) * scale);
        return new ScreenRect(right - width, top, width, DotAreaHeight * scale);
    }
}
