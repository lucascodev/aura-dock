namespace AuraDock.UseCases.Icons.Analysis;

// Fractions of the icon size, so they stay valid for any resolution.
public readonly record struct IconBounds(double Left, double Top, double Width, double Height)
{
    public double Side => Math.Max(Width, Height);
    public double Aspect => Side == 0 ? 0 : Math.Min(Width, Height) / Side;
    public double SquareLeft => Left - ((Side - Width) / 2);
    public double SquareTop => Top - ((Side - Height) / 2);
}
