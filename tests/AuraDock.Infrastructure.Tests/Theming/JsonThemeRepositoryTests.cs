using AuraDock.Domain.Theming.Docking;
using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Tests.Common;
using AuraDock.Infrastructure.Theming;

namespace AuraDock.Infrastructure.Tests.Theming;

public sealed class JsonThemeRepositoryTests : IDisposable
{
    private readonly TemporaryFolder files = new();
    private readonly ConfigurationFolder folder;
    private readonly JsonThemeRepository themes;

    public JsonThemeRepositoryTests()
    {
        files.CreateFolder("config");
        folder = new ConfigurationFolder(files.CreateFolder("app"));
        themes = new JsonThemeRepository(folder);
    }

    [Fact]
    public void WritesTheDefaultTheFirstTime()
    {
        var theme = themes.Load();

        Assert.True(File.Exists(folder.ThemeFile));
        Assert.Equal(theme.Dock, themes.Load().Dock);
    }

    [Fact]
    public void CompletesAFileWithOnlySomeValues()
    {
        File.WriteAllText(folder.ThemeFile, """{ "dock": { "position": "left", "iconSize": 9999 }, "menu": null, }""");

        var theme = themes.Load();

        Assert.Equal(DockPosition.Left, theme.Dock.Position);
        Assert.Equal(96d, theme.Dock.IconSize);
        Assert.NotNull(theme.Menu);
    }

    [Fact]
    public void ABrokenFileKeepsTheLastTheme()
    {
        var theme = themes.Load();

        File.WriteAllText(folder.ThemeFile, "{ broken");

        Assert.Equal(theme, themes.Load());
    }

    public void Dispose() => files.Dispose();
}
