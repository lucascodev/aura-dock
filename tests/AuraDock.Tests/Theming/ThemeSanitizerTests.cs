using AuraDock.Domain.Theming;
using AuraDock.Domain.Theming.Presets;
using AuraDock.UseCases.Theming;

namespace AuraDock.Tests.Theming;

public sealed class ThemeSanitizerTests
{
    [Fact]
    public void BringsBackWhatIsOutOfRange()
    {
        var theme = new ShellTheme();

        var clean = ThemeSanitizer.Sanitize(theme with { Dock = theme.Dock with { IconSize = 9999, TintColor = "zzz" } });

        Assert.Equal(96d, clean.Dock.IconSize);
        Assert.Equal("#FFFFFF", clean.Dock.TintColor);
    }

    [Fact]
    public void EveryPresetIsValid() => Assert.All(
        Enum.GetValues<ShellStyle>().SelectMany(ThemePresets.Get),
        preset => Assert.Equal(preset.Theme.Dock, ThemeSanitizer.Sanitize(preset.Theme).Dock));
}
