using AuraDock.Domain.Files.Places;
using AuraDock.Infrastructure.Files.Recent;
using AuraDock.Infrastructure.Tests.Common;

namespace AuraDock.Infrastructure.Tests.Files;

// Real links of Windows, in a folder that is not the one of the person.
public sealed class RecentFilesTests : IDisposable
{
    private static readonly DateTime Start = new(2026, 12, 25, 9, 0, 0);

    private readonly TemporaryFolder files = new();
    private readonly string links;
    private bool isOn = true;

    public RecentFilesTests() => links = files.CreateFolder("recent");

    [Fact]
    public void TheLastUsedComesFirstAndOnlyOnce()
    {
        if (!OperatingSystem.IsWindows()) return;
        Use(files.CreateFile("work/old.txt"), 1);
        Use(files.CreateFile("work/Relatório é.txt"), 2);
        Use(files.CreateFile("home/new.txt"), 3);
        Use(files.GetPath("work/old.txt"), 4, "old (2)");

        Assert.Equal(["old.txt", "new.txt", "Relatório é.txt"], GetNames());
    }

    [Fact]
    public void AFileUsedAgainGoesBackToTheTop()
    {
        if (!OperatingSystem.IsWindows()) return;
        var recent = Create();
        Use(files.CreateFile("one.txt"), 1);
        Use(files.CreateFile("two.txt"), 2);
        Assert.Equal(["two.txt", "one.txt"], GetNames(recent));

        // The same link may also begin to point to a file with this name in another folder.
        Use(files.CreateFile("other/one.txt"), 3);

        Assert.Equal(["one.txt", "two.txt"], GetNames(recent));
        Assert.Equal(files.GetPath("other/one.txt"), recent.GetItems(false)[0].FullPath);
    }

    [Fact]
    public void WhatIsNotAFileAnymoreDoesNotAppear()
    {
        if (!OperatingSystem.IsWindows()) return;
        Use(files.CreateFile("kept.txt"), 1);
        Use(files.CreateFile("deleted.txt"), 2);
        Use(files.CreateFolder("folder"), 3);
        Use(files.CreateFile("$Recycle.Bin/trash.txt"), 4);
        Use(@"\\wsl.localhost\Missing\home\linux.txt", 5);
        files.CreateFile("recent/damaged.lnk", "this is not a link");
        File.Delete(files.GetPath("deleted.txt"));

        Assert.Equal(["kept.txt"], GetNames());
    }

    [Fact]
    public void HiddenFilesOnlyAppearWhenThePersonAsks()
    {
        if (!OperatingSystem.IsWindows()) return;
        Use(files.CreateFile("hidden.txt"), 1);
        File.SetAttributes(files.GetPath("hidden.txt"), FileAttributes.Hidden);

        Assert.Empty(Create().GetItems(false));
        Assert.Equal("hidden.txt", Assert.Single(Create().GetItems(true)).Name);
    }

    [Fact]
    public void TurnedOffInWindowsThereIsNoPlaceAndNoFile()
    {
        if (!OperatingSystem.IsWindows()) return;
        Use(files.CreateFile("one.txt"), 1);
        Assert.Equal(LocationPath.Recent, Assert.Single(Create().GetPlaces()).Path);

        isOn = false;

        Assert.Empty(Create().GetPlaces());
        Assert.Empty(Create().GetItems(false));
    }

    [Theory]
    [InlineData("", 0, true)]
    [InlineData("Start_TrackDocs", 0, false)]
    [InlineData("Start_TrackDocs", 1, true)]
    [InlineData("ShowRecent", 0, false)]
    [InlineData("NoRecentDocsHistory", 1, false)]
    public void FollowsTheSettingsOfWindows(string changed, int value, bool expected) =>
        Assert.Equal(expected, RecentSetting.IsOn((_, name) => name == changed ? value : null, (_, _) => null));

    [Fact]
    public void ACompanyCanTurnItOffForEveryone() =>
        Assert.False(RecentSetting.IsOn((_, _) => null, (_, name) => name == "NoRecentDocsHistory" ? 1 : null));

    public void Dispose() => files.Dispose();

    private RecentFiles Create() => new(links, () => isOn);

    private List<string> GetNames() => GetNames(Create());

    private static List<string> GetNames(RecentFiles recent) => recent.GetItems(false).Select(item => item.Name).ToList();

    private void Use(string target, int minute, string? name = null)
    {
        dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell")!)!;
        var link = Path.Combine(links, (name ?? Path.GetFileName(target)) + ".lnk");
        var shortcut = shell.CreateShortcut(link);
        shortcut.TargetPath = target;
        shortcut.Save();
        File.SetLastWriteTime(link, Start.AddMinutes(minute));
    }
}
