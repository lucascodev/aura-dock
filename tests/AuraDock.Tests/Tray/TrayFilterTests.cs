using AuraDock.Domain.Theming.TopBar;
using AuraDock.UseCases.Tray;

namespace AuraDock.Tests.Tray;

public sealed class TrayFilterTests
{
    private static readonly TrayIcon Sound = new("sound", "explorer", "", null) { IsNetworkOrSound = true };
    private static readonly TrayIcon Hardware = new("hardware", "explorer", "", null);
    private static readonly TrayIcon Chat = new("chat", "chat", "", null);
    private static readonly IReadOnlyList<TrayIcon> All = [Sound, Hardware, Chat];

    [Fact]
    public void TheSoundOfWindowsDoesNotRepeatTheOneOfTheBar() =>
        Assert.Equal<IEnumerable<TrayIcon>>([Hardware, Chat], TrayFilter.GetShown(All, new TopBarTheme()));

    [Fact]
    public void WithoutTheButtonOfTheBarTheSoundOfWindowsStays() =>
        Assert.Equal<IEnumerable<TrayIcon>>(All, TrayFilter.GetShown(All, new TopBarTheme { ShowNetworkAndSound = false }));

    [Fact]
    public void HiddenAppsAndAHiddenTrayAreRespected()
    {
        Assert.Equal<IEnumerable<TrayIcon>>([Hardware], TrayFilter.GetShown(All, new TopBarTheme { HiddenTrayApps = ["CHAT"] }));
        Assert.Empty(TrayFilter.GetShown(All, new TopBarTheme { ShowTray = false }));
    }
}
