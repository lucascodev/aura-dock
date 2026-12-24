namespace AuraDock.UseCases.Common.Formatting;

// The formats belong to the user and not to a screen, like the current culture of .NET, so there is one for the whole app.
public static class RegionalDisplay
{
    public static DisplayFormats Current { get; private set; } = DisplayFormats.Brazilian;

    // Also raised when only the time zone changed.
    public static event Action? Changed;

    public static void Update(DisplayFormats formats)
    {
        Current = formats;
        Changed?.Invoke();
    }
}
