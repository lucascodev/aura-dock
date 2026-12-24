using AuraDock.Domain.Docking;
using AuraDock.UseCases.Docking;

namespace AuraDock.Tests.Docking;

public sealed class DockEntryListTests
{
    private static readonly DockEntry Chrome = new(DockEntryKind.App, "Chrome", "chrome", "chrome.exe");
    private static readonly DockEntry KeePass = new(DockEntryKind.App, "KeePass", "keepass", "keepass.exe");
    private static readonly DockEntry Trash = new(DockEntryKind.RecycleBin, "Lixeira");
    private static readonly DockEntry Menu = new(DockEntryKind.StartMenu, "Menu");
    private static readonly DockEntry Minimized = new(DockEntryKind.MinimizedWindow, "Janela") { Window = 7 };

    [Fact]
    public void SeparatesPinnedOpenAndMinimized() => Assert.Equal(
        "Chrome | KeePass | Janela Lixeira",
        Describe(DockEntryList.Compose([Chrome, new DockEntry(DockEntryKind.Separator), Trash], [KeePass], [Minimized])));

    [Fact]
    public void ChangesNothingWithoutOpenApps()
    {
        DockEntry[] pinned = [Chrome, Trash];

        Assert.Same(pinned, DockEntryList.Compose(pinned, [], []));
    }

    [Fact]
    public void TheMenuComesFirstInAPanel() => Assert.Equal("Menu Chrome Lixeira", Describe(DockEntryList.MoveLauncherToStart([Chrome, Menu, Trash])));

    [Theory]
    [InlineData(1, "Chrome")]
    [InlineData(2, "KeePass")]
    public void CountsOnlyTheApps(int position, string expected) =>
        Assert.Equal(expected, DockEntryList.FindApp([Menu, Chrome, new DockEntry(DockEntryKind.Separator), KeePass, Minimized, Trash], position)?.Name);

    [Fact]
    public void ThereIsNoAppAfterTheLast() => Assert.Null(DockEntryList.FindApp([Menu, Chrome, Trash], 2));

    private static string Describe(IEnumerable<DockEntry> entries) => string.Join(" ", entries.Select(entry => entry.IsSeparator ? "|" : entry.Name));
}
