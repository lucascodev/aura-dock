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
using AuraDock.Desktop.Features.Terminal;
using AuraDock.UseCases.Computer.Accessibility;
using AuraDock.UseCases.Computer.Appearance;
using AuraDock.UseCases.Computer.Developer;
using AuraDock.UseCases.Computer.Graphics;
using AuraDock.UseCases.Computer.Power;
using AuraDock.UseCases.Computer.Printing;
using AuraDock.UseCases.Computer.Privacy;
using AuraDock.UseCases.Computer.Programs;
using AuraDock.UseCases.Computer.Protection;
using AuraDock.UseCases.Computer.Region;
using AuraDock.UseCases.Computer.ScreenColors;
using AuraDock.UseCases.Computer.Switches;
using AuraDock.UseCases.Notifications.Quiet;
using AuraDock.UseCases.Notifications;
using AuraDock.UseCases.Shell;

namespace AuraDock.Desktop.Features.Preferences;

internal sealed record PreferenceServices
{
    public required ISystemActions System { get; init; }
    public required IWindowsSwitches Switches { get; init; }
    public required GeneralServices General { get; init; }
    public required AccountServices Accounts { get; init; }
    public required IAccentColor Accent { get; init; }
    public required WallpaperServices Wallpapers { get; init; }
    public required TerminalServices Terminal { get; init; }
    public required DisplayServices Display { get; init; }
    public required ScreenColorControl Colors { get; init; }
    public required SoundServices Sound { get; init; }
    public required ConnectionServices Connections { get; init; }
    public required INotifyingApps NotifyingApps { get; init; }
    public required DoNotDisturb DoNotDisturb { get; init; }
    public required PointingServices Pointing { get; init; }
    public required IAccessibilityOptions Accessibility { get; init; }
    public required IPrinters Printers { get; init; }
    public required IPowerTimeouts Timeouts { get; init; }
    public required IPowerPlans PowerPlans { get; init; }
    public required StorageServices Storage { get; init; }
    public required IInstalledPrograms Programs { get; init; }
    public required IStartupApps Startup { get; init; }
    public required IAppPermissions Permissions { get; init; }
    public required ISystemProtection Protection { get; init; }
    public required IRegionalFormats Region { get; init; }
    public required IGraphicsOptions Graphics { get; init; }
    public required UpdateServices Updates { get; init; }
    public required IDeveloperOptions Developer { get; init; }
    public required OwnServices Own { get; init; }
}
