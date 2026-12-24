using AuraDock.Infrastructure.Native.Libraries;

namespace AuraDock.Infrastructure.Common.Settings;

// Open apps only notice a change in the registry when it is announced.
internal static class SettingsBroadcast
{
    public const string Colors = "ImmersiveColorSet";
    public const string Region = "intl";
    public const string Taskbar = "TraySettings";
    private const uint TimeoutMs = 100;

    public static void Announce(string area) => User32.SendMessageTimeoutW(User32.BroadcastWindow, User32.SettingChangedMessage, 0, area, User32.AbortIfHung, TimeoutMs, out _);
}
