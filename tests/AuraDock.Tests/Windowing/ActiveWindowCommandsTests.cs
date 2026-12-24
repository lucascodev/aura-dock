using AuraDock.UseCases.Windowing;

namespace AuraDock.Tests.Windowing;

public sealed class ActiveWindowCommandsTests
{
    private readonly FakeWindows windows = new();
    private readonly ActiveWindowCommands commands;

    public ActiveWindowCommandsTests()
    {
        commands = new ActiveWindowCommands(windows, windows, "AuraDock");
        windows.Add(1, "editor");
        windows.Add(2, "editor");
        windows.Add(3, "AuraDock");
        windows.Add(4, "AuraDock");
        windows.Active = 1;
    }

    [Fact]
    public void MinimizesOnlyTheWindowInUse()
    {
        commands.Minimize();

        Assert.Equal([2, 3, 4], windows.Visible);
    }

    [Fact]
    public void HidesEveryWindowOfTheApp()
    {
        commands.HideApp();

        Assert.Equal([3, 4], windows.Visible);
    }

    [Fact]
    public void ClosesEveryWindowOfTheApp()
    {
        commands.QuitApp();

        Assert.Equal([3, 4], windows.All);
    }

    [Fact]
    public void ClosingOneOfOurAppsKeepsTheOthers()
    {
        windows.Active = 3;
        commands.QuitApp();

        Assert.Equal([1, 2, 4], windows.All);
    }

    [Fact]
    public void DoesNothingWithoutAWindowInUse()
    {
        windows.Active = 0;
        commands.QuitApp();

        Assert.Equal([1, 2, 3, 4], windows.All);
    }
}
