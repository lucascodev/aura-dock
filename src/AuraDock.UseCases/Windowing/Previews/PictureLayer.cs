namespace AuraDock.UseCases.Windowing.Previews;

// Premultiplied BGRA pixels placed over a window, in pixels from its corner.
public sealed record PictureLayer(int Left, int Top, int Width, int Height, uint[] Pixels)
{
    public PictureLayer MoveBy(int x, int y) => this with { Left = Left + x, Top = Top + y };
}
