using System.Net.Http;
using System.Windows.Threading;
using AuraDock.Desktop.Features.Preferences.OwnSettings;
using AuraDock.Desktop.Features.Preferences.Region;
using AuraDock.Desktop.Shell;
using AuraDock.Infrastructure.AppUpdates;
using AuraDock.Infrastructure.Computer.ScreenColors;
using AuraDock.Infrastructure.Notifications;
using AuraDock.UseCases.AppUpdates;
using AuraDock.UseCases.Computer.ScreenColors;
using AuraDock.UseCases.Notifications.Quiet;

namespace AuraDock.Desktop.Composition;

// What keeps working by itself while the app is open.
internal sealed class BackgroundServices : IDisposable
{
    private readonly ScreenColorEffect effect;
    private readonly RegionalWatcher region;
    private readonly HttpClient updateClient = UpdateClient.Create();

    public BackgroundServices(CoreServices core)
    {
        effect = new ScreenColorEffect(core.Folder.Log);
        region = new RegionalWatcher(core.Region, Dispatcher.CurrentDispatcher);
        Colors = new ScreenColorControl(effect, new JsonScreenColorSettingsRepository(core.Folder), TimeProvider.System);
        DoNotDisturb = new DoNotDisturb(new QuietMode(core.Folder.Log), new JsonQuietSettingsRepository(core.Folder), TimeProvider.System);
        Updates = CreateUpdates(core);
    }

    public ScreenColorControl Colors { get; }
    public DoNotDisturb DoNotDisturb { get; }
    public AppUpdateServices Updates { get; }

    // The first screens already need the formats of the region.
    public void StartRegion() => region.Start();

    public void Start(Action<bool> showQuiet, Action<AppRelease> announceUpdate)
    {
        Colors.Start();
        DoNotDisturb.Changed += () => showQuiet(DoNotDisturb.IsOn);
        DoNotDisturb.Start();
        Updates.Notice.Found += announceUpdate;
        Updates.Notice.Start();
    }

    public void Dispose()
    {
        Colors.Dispose();
        region.Dispose();
        DoNotDisturb.Dispose();
        effect.Dispose();
        Updates.Notice.Dispose();
        updateClient.Dispose();
    }

    private AppUpdateServices CreateUpdates(CoreServices core)
    {
        var search = new UpdateSearch(new GitHubReleases(updateClient), AppVersion.Current);
        var installer = new UpdateInstaller(new UpdateDownload(updateClient, UpdateInstaller.DownloadFolder), AppContext.BaseDirectory);
        return new AppUpdateServices(search, installer, new UpdateNotice(search, new JsonUpdateNoticeRepository(core.Folder), core.Folder, TimeProvider.System));
    }
}
