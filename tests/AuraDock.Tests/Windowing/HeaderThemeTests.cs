using AuraDock.Domain.Theming.Windowing;

namespace AuraDock.Tests.Windowing;

public sealed class HeaderThemeTests
{
    [Fact]
    public void AnExcludedAppKeepsItsHeader()
    {
        var theme = new HeaderTheme().Exclude("cmd");

        Assert.False(theme.Covers("CMD"));
        Assert.True(theme.Covers("notepad"));
    }

    [Fact]
    public void ExcludingTwiceKeepsOneEntry() => Assert.Single(new HeaderTheme().Exclude("cmd").Exclude("CMD").ExcludedApps);
}
