namespace AuraDock.Domain.Windowing.Headers;

public static class KnownButtonLayouts
{
    // Splash screens and updaters of the same apps have no buttons.
    private const double MinimumWindowWidth = 500;

    private static readonly ButtonLayout Discord = new(16, 36, 16);

    private static readonly Dictionary<string, ButtonLayout> Layouts = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Docker Desktop"] = new(33, 46, 31.5),
        ["Discord"] = Discord,
        ["DiscordPTB"] = Discord,
        ["DiscordCanary"] = Discord
    };

    public static ButtonLayout? Find(string processName, double windowWidth) =>
        windowWidth >= MinimumWindowWidth ? Layouts.GetValueOrDefault(processName) : null;
}
