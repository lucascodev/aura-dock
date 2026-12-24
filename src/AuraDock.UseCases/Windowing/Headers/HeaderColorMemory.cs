using AuraDock.Domain.Windowing.Headers;

namespace AuraDock.UseCases.Windowing.Headers;

// Remembers the header colors already seen, so a window that opens or is maximized starts with the right one.
public sealed class HeaderColorMemory
{
    private readonly Dictionary<(nint Handle, HeaderLook Look), HeaderColorSample> windows = [];
    private readonly Dictionary<(string ProcessName, HeaderLook Look), HeaderColorSample> apps = [];

    public void Remember(WindowHeader header, HeaderColorSample sample)
    {
        windows[(header.Handle, HeaderLook.Of(header))] = sample;
        apps[(header.ProcessName, HeaderLook.Of(header))] = sample;
    }

    // The window itself is the best source, and then another one of the same app.
    public HeaderColorSample? Find(WindowHeader header) =>
        windows.TryGetValue((header.Handle, HeaderLook.Of(header)), out var own) ? own
        : apps.GetValueOrDefault((header.ProcessName, HeaderLook.Of(header)));

    public void Forget(Predicate<nint> isGone)
    {
        foreach (var key in windows.Keys.Where(key => isGone(key.Handle)).ToList()) windows.Remove(key);
    }
}
