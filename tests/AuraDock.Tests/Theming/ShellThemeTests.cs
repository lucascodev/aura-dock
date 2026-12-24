using AuraDock.Domain.Theming;
using AuraDock.Domain.Theming.Docking;
using AuraDock.Domain.Theming.Panels;
using AuraDock.Domain.Theming.Presets;

namespace AuraDock.Tests.Theming;

public sealed class ShellThemeTests
{
    private static ShellTheme Kde => ThemePresets.Get(ShellStyle.Kde)[0].Theme;

    [Fact]
    public void ThePanelTakesNothingFromTheTop()
    {
        Assert.True(Kde.HasPanel);
        Assert.Equal(0d, Kde.BarRoom);
    }

    [Fact]
    public void OnTheSideTheBarGoesBackToTheTop()
    {
        var side = Kde with { Dock = Kde.Dock with { Position = DockPosition.Left } };

        Assert.False(side.HasPanel);
        Assert.Equal(side.TopBar.Height, side.BarRoom);
        Assert.True(side.FillsSide);
    }

    [Fact]
    public void ThePanelGoesToTheEdgeOnlyWhileAWindowTouchesIt()
    {
        Assert.Equal(Kde.Dock, Kde.WithFittedDock().Dock);
        Assert.Equal(0d, Kde.WithFittedDock(isTouched: true).Dock.EdgeDistance);
        Assert.Equal(new ShellTheme().Dock, new ShellTheme().WithFittedDock(isTouched: true).Dock);
    }

    [Fact]
    public void TheDockOfMacFloatsOnTheSide() =>
        Assert.False(new ShellTheme { Dock = new DockTheme { Position = DockPosition.Left } }.FillsSide);

    [Fact]
    public void EveryPresetIsValidAndBelongsToItsStyle()
    {
        foreach (var style in Enum.GetValues<ShellStyle>())
        {
            foreach (var preset in ThemePresets.Get(style))
            {
                Assert.Equal(style, preset.Theme.Style);
                var sanitized = ThemeSanitizer.Sanitize(preset.Theme);
                Assert.Equal(preset.Theme.Dock, sanitized.Dock);
                Assert.Equal(preset.Theme.Panels, sanitized.Panels);
                Assert.Equal(preset.Theme.Launcher, sanitized.Launcher);
            }
        }
    }

    [Fact]
    public void TheCornersOfThePanelsFollowTheMenusUntilChosen()
    {
        Assert.Null(ThemeSanitizer.Sanitize(new ShellTheme()).Panels.CornerRadius);
        Assert.Equal(40d, ThemeSanitizer.Sanitize(new ShellTheme { Panels = new PanelTheme { CornerRadius = 90 } }).Panels.CornerRadius);
    }
}
