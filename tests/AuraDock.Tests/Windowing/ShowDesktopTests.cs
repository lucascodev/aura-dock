using AuraDock.UseCases.Windowing;

namespace AuraDock.Tests.Windowing;

public sealed class ShowDesktopTests
{
    private readonly FakeWindows windows = new();

    [Fact]
    public void PutsEveryWindowAwayAndBringsThemBackInTheSameOrder()
    {
        windows.Add(1, "editor");
        windows.Add(2, "browser");
        var desktop = new ShowDesktop(windows, windows);

        desktop.Toggle();
        Assert.Empty(windows.Visible);

        desktop.Toggle();
        Assert.Equal([1, 2], windows.Visible);
    }

    [Fact]
    public void LeavesWhatWasAlreadyMinimized()
    {
        windows.Add(1, "editor");
        windows.Add(2, "browser", isMinimized: true);
        var desktop = new ShowDesktop(windows, windows);

        desktop.Toggle();
        desktop.Toggle();

        Assert.Equal([1], windows.Visible);
    }

    [Fact]
    public void ForgetsAWindowClosedInTheMeantime()
    {
        windows.Add(1, "editor");
        windows.Add(2, "browser");
        var desktop = new ShowDesktop(windows, windows);

        desktop.Toggle();
        windows.Close(windows.Describe(1));
        desktop.Toggle();

        Assert.Equal([2], windows.Visible);
    }

    [Fact]
    public void DoesNotTouchOverlays()
    {
        windows.Add(1, "recorder", isOverlay: true);
        new ShowDesktop(windows, windows).Toggle();

        Assert.Equal([1], windows.Visible);
    }
}
