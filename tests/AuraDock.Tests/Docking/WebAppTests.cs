using AuraDock.Domain.Docking;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Docking;
using AuraDock.UseCases.Launcher;

namespace AuraDock.Tests.Docking;

public sealed class WebAppTests
{
    private const string BrowserPath = @"C:\Chrome\chrome.exe";

    private static readonly WebApp Mail = new("Chrome._crx_mail.UserData.Profile1", "Mail");
    private static readonly WebApp OtherMail = new("Chrome._crx_mail.UserData.Profile2", "Mail (1)");
    private static readonly WebApp Notes = new("Chrome._crx_notes.UserData.Profile1", "Notes");

    private static readonly DockEntry Browser = new(DockEntryKind.App, "Chrome", "chrome", @"shell:AppsFolder\Chrome", true);

    [Fact]
    public void TheWindowGoesToItsOwnIcon()
    {
        Assert.True(Pin(Mail).BelongsTo(Open(1, Mail)));
        Assert.False(Browser.BelongsTo(Open(1, Mail)));
    }

    [Fact]
    public void TheBrowserKeepsItsWindows()
    {
        Assert.True(Browser.BelongsTo(Open(1)));
        Assert.False(Pin(Mail).BelongsTo(Open(1)));
        Assert.False((Pin(Mail) with { ProcessName = "chrome" }).BelongsTo(Open(1)));
    }

    [Fact]
    public void AppsAndProfilesAreNotMixed()
    {
        Assert.False(Pin(Mail).BelongsTo(Open(1, Notes)));
        Assert.False(Pin(Mail).BelongsTo(Open(1, OtherMail)));
    }

    [Fact]
    public void AMinimizedWindowDoesNotAnswerForItsApp() =>
        Assert.False(new DockEntry(DockEntryKind.MinimizedWindow, "Mail", "", Mail.Target, true).BelongsTo(Open(1, Mail)));

    [Fact]
    public void EachOneIsAnOpenAppBesideTheBrowser()
    {
        var clock = new ManualClock();
        var running = new RunningApps(new FileTitles(), clock);
        AppWindow[] windows = [Open(1), Open(2, Mail), Open(3, Mail), Open(4, Notes)];
        running.Update(windows);
        clock.Now += TimeSpan.FromSeconds(1);
        running.Update(windows);

        Assert.Equal("chrome Mail Notes", Describe(running.Entries));
        Assert.Equal(Mail.Target, running.Entries[1].Target);
        Assert.Equal("Mail | chrome Notes", Describe(DockEntryList.Compose([Pin(Mail)], running.Entries, [])));
    }

    [Fact]
    public void RemovingOneKeepsTheOthers()
    {
        var dock = new FakeDock(Mail, OtherMail, Notes);
        var pin = new PinToDock(dock, dock);

        pin.Remove(Pin(Mail));

        Assert.Equal("Mail (1) Notes", string.Join(" ", dock.LoadDefinitions().Select(item => item.Name)));
        Assert.False(pin.IsPinned(Pin(Mail)));
        Assert.True(pin.IsPinned(Pin(Notes)));
    }

    [Fact]
    public void AnOpenOneIsKeptInTheDockWithItsOwnShortcut()
    {
        var dock = new FakeDock(Mail, OtherMail, Notes);
        var pin = new PinToDock(dock, dock);
        pin.Remove(Pin(Notes));

        pin.Execute(new DockEntry(DockEntryKind.App, "Notes", "chrome", Notes.Target, true));

        Assert.Equal("Notes", dock.LoadDefinitions()[^1].StartApp);
        Assert.True(pin.IsPinned(Pin(Notes)));
    }

    private static DockEntry Pin(WebApp app) => new(DockEntryKind.App, app.Name, "chrome_proxy", app.Target, true);

    private static AppWindow Open(nint handle, WebApp? app = null) => new(handle, "chrome", BrowserPath, false, false, false, default) { WebApp = app };

    private static string Describe(IEnumerable<DockEntry> entries) => string.Join(" ", entries.Select(entry => entry.IsSeparator ? "|" : entry.Name));

    private sealed class ManualClock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = DateTimeOffset.UnixEpoch;

        public override DateTimeOffset GetUtcNow() => Now;
    }

    private sealed class FileTitles : IAppTitleResolver
    {
        public string Resolve(string processPath) => Path.GetFileNameWithoutExtension(processPath);
    }

    private sealed class FakeDock(params WebApp[] apps) : IDockEntryRepository, IInstalledApps
    {
        private IReadOnlyList<DockItemDefinition> items =
            [.. apps.Select(app => new DockItemDefinition { Name = app.Name, StartApp = app.Name, Process = "chrome_proxy" })];

        public IReadOnlyList<DockEntry> Load() => items.Select(Resolve).OfType<DockEntry>().ToList();

        public IReadOnlyList<DockItemDefinition> LoadDefinitions() => items;

        public DockEntry? Resolve(DockItemDefinition definition) => Pin(apps.First(app => app.Name == definition.StartApp));

        public void Save(IReadOnlyList<DockItemDefinition> definitions) => items = definitions;

        public IReadOnlyList<InstalledApp> GetAll() => apps.Select(app => new InstalledApp(app.Name, app.Target)).ToList();

        public string GetProcessName(InstalledApp app) => "chrome_proxy";
    }
}
