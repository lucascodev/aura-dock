using AuraDock.Infrastructure.Common.Settings;
using AuraDock.UseCases.Computer.Appearance;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Computer.Appearance;

public sealed class ColorModeControl : IColorModeControl
{
    private const string PersonalizeKey = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
    private const string AppsValue = "AppsUseLightTheme";
    private const string SystemValue = "SystemUsesLightTheme";

    public bool IsDark
    {
        get
        {
            return UserRegistry.Read(PersonalizeKey, AppsValue) is 0;
        }
    }

    public void SetDark(bool isDark)
    {
        using (var key = Registry.CurrentUser.CreateSubKey(PersonalizeKey))
        {
            var value = isDark ? 0 : 1;
            key.SetValue(AppsValue, value, RegistryValueKind.DWord);
            key.SetValue(SystemValue, value, RegistryValueKind.DWord);
        }
        SettingsBroadcast.Announce(SettingsBroadcast.Colors);
    }
}
