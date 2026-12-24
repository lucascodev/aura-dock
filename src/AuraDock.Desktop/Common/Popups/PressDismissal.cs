using AuraDock.Desktop.Common.Windowing;

namespace AuraDock.Desktop.Common.Popups;

// Pressing the button that opened a panel closes it by taking the focus away, and the release would open it again.
internal sealed class PressDismissal
{
    private const long PressMs = 600;

    private long? dismissedAt;

    public void Record() => dismissedAt = WindowPlatform.Pointer.IsPressed ? Environment.TickCount64 : null;

    // Answers only once, so the next click opens the panel.
    public bool Consume()
    {
        var isSamePress = dismissedAt is { } time && Environment.TickCount64 - time < PressMs;
        dismissedAt = null;
        return isSamePress;
    }
}
