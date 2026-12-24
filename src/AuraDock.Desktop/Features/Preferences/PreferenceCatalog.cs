using System.Windows;
using AuraDock.Desktop.Features.Preferences.Accessibility;
using AuraDock.Desktop.Features.Preferences.Accounts;
using AuraDock.Desktop.Features.Preferences.Appearance;
using AuraDock.Desktop.Features.Preferences.Connectivity;
using AuraDock.Desktop.Features.Preferences.Developer;
using AuraDock.Desktop.Features.Preferences.Display;
using AuraDock.Desktop.Features.Preferences.Files;
using AuraDock.Desktop.Features.Preferences.Games;
using AuraDock.Desktop.Features.Preferences.General;
using AuraDock.Desktop.Features.Preferences.Notifications;
using AuraDock.Desktop.Features.Preferences.OwnSettings;
using AuraDock.Desktop.Features.Preferences.Pointing;
using AuraDock.Desktop.Features.Preferences.Power;
using AuraDock.Desktop.Features.Preferences.Printing;
using AuraDock.Desktop.Features.Preferences.Privacy;
using AuraDock.Desktop.Features.Preferences.Programs;
using AuraDock.Desktop.Features.Preferences.Region;
using AuraDock.Desktop.Features.Preferences.Sound;
using AuraDock.Desktop.Features.Preferences.Storage;
using AuraDock.Desktop.Features.Preferences.Terminal;
using AuraDock.Desktop.Features.Preferences.Typography;
using AuraDock.Desktop.Features.Preferences.Updates;
using AuraDock.Desktop.Features.Preferences.Wallpapers;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Notifications.Quiet;

namespace AuraDock.Desktop.Features.Preferences;

// The order here is the order on the side of the window.
internal static class PreferenceCatalog
{
    public static IReadOnlyList<PreferencePage> CreatePages(PreferenceServices services, PreferenceNavigation navigation, ShellTheme theme, Window owner)
    {
        var page = new PageContext(services.System, services.Switches, navigation, theme, owner);
        IPreferencePage[] pages =
        [
            new GeneralPage(services.General, page),
            new AppearancePage(services.Accent, page),
            new WallpaperPage(services.Wallpapers, page),
            new FontsPage(),
            new TerminalPage(services.Terminal, page),
            new DisplayPage(services.Display, services.Colors, page),
            new SoundPage(services.Sound, page),
            new NetworkPage(services.Connections, page),
            new NotificationsPage(services.NotifyingApps, services.DoNotDisturb, page),
            new PointingPage(services.Pointing, services.Accessibility, page),
            new PrintersPage(services.Printers, page),
            new PowerPage(services.Timeouts, services.PowerPlans, page),
            new StoragePage(services.Storage, page),
            new ProgramsPage(services.Programs, page),
            new StartupPage(services.Startup, page),
            new FilesPage(page),
            new PrivacyPage(services.Permissions, services.Protection, page),
            new AccountsPage(services.Accounts, page),
            new RegionPage(services.Region, page),
            new AccessibilityPage(services.Accessibility, services.Colors, page),
            new GamesPage(services.Graphics, services.Storage.Folders, services.Storage.Transfer, page),
            new UpdatesPage(services.Updates, page),
            new DeveloperPage(services.Developer),
            new AuraDockPage(services.Own, page)
        ];
        return pages.Select(item => item.Create()).ToList();
    }
}
