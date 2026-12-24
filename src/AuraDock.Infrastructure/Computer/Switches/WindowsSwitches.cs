using AuraDock.Infrastructure.Common.Settings;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Computer.Switches;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Computer.Switches;

public sealed class WindowsSwitches : IWindowsSwitches
{
    private const string Windows = @"Software\Microsoft\Windows\CurrentVersion\";
    private const string SignInKey = @"Software\Microsoft\Windows NT\CurrentVersion\Winlogon";
    private const string CaptureKey = Windows + "GameDVR";
    private const string CleanupKey = Windows + @"StorageSense\Parameters\StoragePolicy";
    private const int AssociationsChanged = 0x08000000;

    private sealed record Location(string Key, string Value, int On, int Off, bool Default);

    private static readonly Dictionary<WindowsSwitch, Location> Locations = new()
    {
        [WindowsSwitch.DarkApps] = new(Windows + @"Themes\Personalize", "AppsUseLightTheme", 0, 1, false),
        [WindowsSwitch.DarkSystem] = new(Windows + @"Themes\Personalize", "SystemUsesLightTheme", 0, 1, false),
        [WindowsSwitch.Transparency] = new(Windows + @"Themes\Personalize", "EnableTransparency", 1, 0, true),
        [WindowsSwitch.ShowFileExtensions] = new(Windows + @"Explorer\Advanced", "HideFileExt", 0, 1, false),
        [WindowsSwitch.ShowHiddenFiles] = new(Windows + @"Explorer\Advanced", "Hidden", 1, 2, false),
        [WindowsSwitch.ClipboardHistory] = new(@"Software\Microsoft\Clipboard", "EnableClipboardHistory", 1, 0, false),
        [WindowsSwitch.GameMode] = new(@"Software\Microsoft\GameBar", "AutoGameModeEnabled", 1, 0, true),
        [WindowsSwitch.AdvertisingId] = new(Windows + "AdvertisingInfo", "Enabled", 1, 0, true),
        [WindowsSwitch.AutoPlay] = new(Windows + @"Explorer\AutoplayHandlers", "DisableAutoplay", 0, 1, true),
        [WindowsSwitch.NotificationBanners] = new(Windows + "PushNotifications", "ToastEnabled", 1, 0, true),
        [WindowsSwitch.TailoredExperiences] = new(Windows + "Privacy", "TailoredExperiencesWithDiagnosticDataEnabled", 1, 0, true),
        [WindowsSwitch.AppLaunchTracking] = new(Windows + @"Explorer\Advanced", "Start_TrackProgs", 1, 0, true),
        [WindowsSwitch.LanguageListForSites] = new(@"Control Panel\International\User Profile", "HttpAcceptLanguageOptOut", 0, 1, true),
        [WindowsSwitch.AlwaysShowScrollBars] = new(@"Control Panel\Accessibility", "DynamicScrollbars", 0, 1, false),
        [WindowsSwitch.Autocorrection] = new(@"Software\Microsoft\TabletTip\1.7", "EnableAutocorrection", 1, 0, true),
        [WindowsSwitch.Spelling] = new(@"Software\Microsoft\TabletTip\1.7", "EnableSpellchecking", 1, 0, true),
        [WindowsSwitch.TypingSuggestions] = new(@"Software\Microsoft\Input\Settings", "EnableHwkbTextPrediction", 1, 0, false),
        [WindowsSwitch.StorageCleanup] = new(CleanupKey, "01", 1, 0, false),
        [WindowsSwitch.TemporaryFilesCleanup] = new(CleanupKey, "04", 1, 0, true),
        [WindowsSwitch.GameBarButton] = new(@"Software\Microsoft\GameBar", "UseNexusForGameBarEnabled", 1, 0, true),
        [WindowsSwitch.GameCapture] = new(CaptureKey, "AppCaptureEnabled", 1, 0, true),
        [WindowsSwitch.BackgroundRecording] = new(CaptureKey, "HistoricalCaptureEnabled", 1, 0, false),
        [WindowsSwitch.RecordingSound] = new(CaptureKey, "AudioCaptureEnabled", 1, 0, true),
        [WindowsSwitch.RecordingCursor] = new(CaptureKey, "CursorCaptureEnabled", 1, 0, true),
        [WindowsSwitch.DynamicLock] = new(SignInKey, "EnableGoodbye", 1, 0, false),
        [WindowsSwitch.ReopenApps] = new(SignInKey, "RestartApps", 1, 0, false)
    };

    public bool Get(WindowsSwitch option)
    {
        var location = Locations[option];
        return UserRegistry.Read(location.Key, location.Value) is int value ? value == location.On : location.Default;
    }

    public void Set(WindowsSwitch option, bool isOn)
    {
        var location = Locations[option];
        using (var key = Registry.CurrentUser.CreateSubKey(location.Key))
        {
            key.SetValue(location.Value, isOn ? location.On : location.Off, RegistryValueKind.DWord);
        }
        Announce(option);
    }

    // Open apps only notice the change when Windows announces it.
    private static void Announce(WindowsSwitch option)
    {
        if (option is WindowsSwitch.DarkApps or WindowsSwitch.DarkSystem or WindowsSwitch.Transparency)
        {
            SettingsBroadcast.Announce(SettingsBroadcast.Colors);
        }
        if (option is WindowsSwitch.ShowFileExtensions or WindowsSwitch.ShowHiddenFiles) Shell32.SHChangeNotify(AssociationsChanged, 0, 0, 0);
    }
}
