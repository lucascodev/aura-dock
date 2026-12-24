using System.Windows.Threading;
using AuraDock.Desktop.Features.Preferences.Region;
using AuraDock.Infrastructure.Computer.ScreenColors;
using AuraDock.Infrastructure.Notifications;
using AuraDock.UseCases.Computer.ScreenColors;
using AuraDock.UseCases.Notifications.Quiet;

namespace AuraDock.Desktop.Composition;

// What keeps working by itself while the app is open.
internal sealed class BackgroundServices : IDisposable
{
    private readonly ScreenColorEffect effect;
    private readonly RegionalWatcher region;

    public BackgroundServices(CoreServices core)
    {
        effect = new ScreenColorEffect(core.Folder.Log);
        region = new RegionalWatcher(core.Region, Dispatcher.CurrentDispatcher);
        Colors = new ScreenColorControl(effect, new JsonScreenColorSettingsRepository(core.Folder), TimeProvider.System);
        DoNotDisturb = new DoNotDisturb(new QuietMode(core.Folder.Log), new JsonQuietSettingsRepository(core.Folder), TimeProvider.System);
    }

    public ScreenColorControl Colors { get; }
    public DoNotDisturb DoNotDisturb { get; }

    // The first screens already need the formats of the region.
    public void StartRegion() => region.Start();

    public void Start(Action<bool> showQuiet)
    {
        Colors.Start();
        DoNotDisturb.Changed += () => showQuiet(DoNotDisturb.IsOn);
        DoNotDisturb.Start();
    }

    public void Dispose()
    {
        Colors.Dispose();
        region.Dispose();
        DoNotDisturb.Dispose();
        effect.Dispose();
    }
}
