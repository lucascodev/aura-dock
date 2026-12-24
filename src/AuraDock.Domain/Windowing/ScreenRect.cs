namespace AuraDock.Domain.Windowing;

public readonly record struct ScreenRect(double Left, double Top, double Width, double Height)
{
    public double Right => Left + Width;
    public double Bottom => Top + Height;
    public double CenterX => Left + (Width / 2);
    public double CenterY => Top + (Height / 2);
}
