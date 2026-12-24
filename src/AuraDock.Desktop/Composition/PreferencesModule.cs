using AuraDock.Desktop.Features.Preferences.Accounts;
using AuraDock.Desktop.Features.Preferences.Connectivity;
using AuraDock.Desktop.Features.Preferences.Display;
using AuraDock.Desktop.Features.Preferences.General;
using AuraDock.Desktop.Features.Preferences.OwnSettings;
using AuraDock.Desktop.Features.Preferences.Pointing;
using AuraDock.Desktop.Features.Preferences.Sound;
using AuraDock.Desktop.Features.Preferences.Storage;
using AuraDock.Desktop.Features.Preferences.Updates;
using AuraDock.Desktop.Features.Preferences.Wallpapers;
using AuraDock.Desktop.Features.Preferences;
using AuraDock.Desktop.Features.Terminal;
using AuraDock.Infrastructure.Computer.Accessibility;
using AuraDock.Infrastructure.Computer.Accounts;
using AuraDock.Infrastructure.Computer.Appearance;
using AuraDock.Infrastructure.Computer.Connectivity.Bluetooth;
using AuraDock.Infrastructure.Computer.Connectivity;
using AuraDock.Infrastructure.Computer.Developer;
using AuraDock.Infrastructure.Computer.Display;
using AuraDock.Infrastructure.Computer.Graphics;
using AuraDock.Infrastructure.Computer.Machine;
using AuraDock.Infrastructure.Computer.Pointing;
using AuraDock.Infrastructure.Computer.Power;
using AuraDock.Infrastructure.Computer.Printing;
using AuraDock.Infrastructure.Computer.Privacy;
using AuraDock.Infrastructure.Computer.Programs;
using AuraDock.Infrastructure.Computer.Protection;
using AuraDock.Infrastructure.Computer.Sound;
using AuraDock.Infrastructure.Computer.Switches;
using AuraDock.Infrastructure.Computer.Updates;
using AuraDock.Infrastructure.Files.Locations;
using AuraDock.Infrastructure.Notifications;
using AuraDock.Infrastructure.Storage.Analysis;
using AuraDock.Infrastructure.Storage.Cleaning;
using AuraDock.UseCases.Notifications.Quiet;
using AuraDock.UseCases.Wallpapers;

namespace AuraDock.Desktop.Composition;

internal static class PreferencesModule
{
    public static PreferenceServices Create(CoreServices core, BackgroundServices background, TerminalServices terminal, WallpaperRotation wallpapers, LanguageServices language)
    {
        var startup = new StartupApps();
        return new PreferenceServices
        {
            System = core.System,
            Switches = new WindowsSwitches(),
            General = new GeneralServices(core.Machine, new SystemMaintenance()),
            Accounts = new AccountServices(new WindowsAccounts(new AccountPhoto(core.Folder)), new SavedCredentials()),
            Accent = new AccentColor(),
            Wallpapers = new WallpaperServices(core.Wallpaper, wallpapers, new LockScreenPicture()),
            Terminal = terminal,
            Display = new DisplayServices(new DisplayModes(), core.Brightness, new Monitors()),
            Colors = background.Colors,
            Sound = new SoundServices(core.Volume, new AudioDevices(), new AppVolumes(core.Titles)),
            Connections = new ConnectionServices(new WirelessNetworks(), new BluetoothDevices(), new VpnConnections(), new ProxyControl(), core.Radios, new NetworkAdapters(), new NetworkDetailsSource()),
            NotifyingApps = new NotifyingApps(core.StartApps),
            DoNotDisturb = background.DoNotDisturb,
            Pointing = new PointingServices(new InputPreferences(), new PointerColor(core.Folder), new KeyboardLayouts()),
            Accessibility = new AccessibilityOptions(),
            Printers = new Printers(),
            Timeouts = new PowerTimeouts(),
            PowerPlans = new PowerPlans(),
            Storage = CreateStorage(core),
            Programs = new InstalledPrograms(),
            Startup = startup,
            Permissions = new AppPermissions(core.StartApps, core.Titles),
            Protection = new SystemProtection(),
            Region = core.Region,
            Graphics = new GraphicsOptions(core.Titles),
            Updates = new UpdateServices(new SystemUpdates(), new UpdatePause(TimeProvider.System), core.Machine),
            Developer = new DeveloperOptions(),
            Own = new OwnServices(startup, core.Machine, background.Updates, language, core.Folder.FullPath)
        };
    }

    private static StorageServices CreateStorage(CoreServices core) => new(
        new StorageAnalyzer(),
        new Cleanup(core.Trash, Cleanup.CreateDefaultTargets(), TimeProvider.System),
        new ProjectLeftovers(),
        new DuplicateFinder(),
        core.Trash,
        new WindowsNumbers(),
        new PersonalFolders(),
        core.Transfer);
}
