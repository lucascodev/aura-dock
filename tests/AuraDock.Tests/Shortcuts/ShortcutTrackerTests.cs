using AuraDock.Domain.Theming;
using AuraDock.UseCases.Shortcuts;

namespace AuraDock.Tests.Shortcuts;

public sealed class ShortcutTrackerTests
{
    private const int Windows = 0x5B;
    private const int Escape = 0x1B;

    private readonly ShortcutTracker tracker = new() { Enabled = ActiveShortcuts.Get(new ShellTheme()) };

    [Fact]
    public void TheWindowsKeyAloneOpensTheApps()
    {
        Press(Windows);

        Assert.Equal(ShellShortcut.Launcher, Release(Windows).Shortcut);
    }

    [Fact]
    public void TheWindowsKeyWithAnotherOneBelongsToWindows()
    {
        Press(Windows);
        Press('D', HeldModifiers.Windows);
        Release('D', HeldModifiers.Windows);

        Assert.Null(Release(Windows).Shortcut);
    }

    [Theory]
    [InlineData('E', ShellShortcut.Files)]
    [InlineData('I', ShellShortcut.Settings)]
    [InlineData('A', ShellShortcut.QuickSettings)]
    [InlineData('N', ShellShortcut.Notifications)]
    [InlineData('S', ShellShortcut.Search)]
    public void AnswersOncePerPress(char key, ShellShortcut shortcut)
    {
        Press(Windows);

        Assert.Equal(shortcut, Press(key, HeldModifiers.Windows).Shortcut);
        var repeated = Press(key, HeldModifiers.Windows);
        Assert.Null(repeated.Shortcut);
        Assert.True(repeated.IsSwallowed);
    }

    [Fact]
    public void KeepsTheScreenCaptureOfWindows() => Assert.False(Press('S', HeldModifiers.Windows | HeldModifiers.Shift).IsSwallowed);

    [Fact]
    public void OpensTheTaskManager() => Assert.Equal(ShellShortcut.TaskManager, Press(Escape, HeldModifiers.Control | HeldModifiers.Shift).Shortcut);

    [Fact]
    public void LetsOrdinaryTypingPass() => Assert.Equal(default, Press('E'));

    private ShortcutMatch Press(int key, HeldModifiers held = 0) => tracker.Track(key, true, held);

    private ShortcutMatch Release(int key, HeldModifiers held = 0) => tracker.Track(key, false, held);
}
