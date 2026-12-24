using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Docking;

namespace AuraDock.Tests.Docking;

public sealed class PanelContactTests
{
    private static readonly ScreenRect Panel = new(8, 986, 1904, 46);

    [Fact]
    public void AMaximizedWindowTouchesThePanel() => Assert.True(IsTouched(new ScreenRect(0, 0, 1920, 1034)));

    [Fact]
    public void AWindowInTheMiddleOfTheScreenLeavesItFloating() => Assert.False(IsTouched(new ScreenRect(200, 100, 800, 600)));

    [Fact]
    public void AWindowOnAnotherScreenDoesNotCount()
    {
        Assert.False(IsTouched(new ScreenRect(1920, 0, 1920, 1080)));
        Assert.False(IsTouched(new ScreenRect(0, 1080, 1920, 1080)));
    }

    [Fact]
    public void MinimizedAndDrawnOverTheScreenDoNotCount()
    {
        var window = Create(new ScreenRect(0, 0, 1920, 1034));

        Assert.False(PanelContact.IsTouched([window with { IsMinimized = true }, window with { IsOverlay = true }], Panel));
    }

    private static bool IsTouched(ScreenRect bounds) => PanelContact.IsTouched([Create(bounds)], Panel);

    private static AppWindow Create(ScreenRect bounds) => new(1, "editor", @"C:\Apps\editor.exe", false, false, false, bounds);
}
