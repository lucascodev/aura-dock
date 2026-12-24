namespace AuraDock.UseCases.Windowing.Previews;

public interface IWindowThumbnails
{
    // Null when the window has no image worth showing.
    IWindowThumbnail? TryCreate(nint stage, nint window);
}
