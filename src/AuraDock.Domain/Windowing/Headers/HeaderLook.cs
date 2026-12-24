namespace AuraDock.Domain.Windowing.Headers;

// Apps use one color for each of these situations, and change it at the same moment the window changes.
public readonly record struct HeaderLook(bool IsMaximized, bool IsActive)
{
    public static HeaderLook Of(WindowHeader header) => new(header.IsMaximized, header.IsActive);
}
