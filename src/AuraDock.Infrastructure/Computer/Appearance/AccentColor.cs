using AuraDock.Infrastructure.Common.Settings;
using AuraDock.UseCases.Computer.Appearance;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Computer.Appearance;

// Windows has no public way to change this color, so the same values that its settings write are written here.
public sealed class AccentColor : IAccentColor
{
    private const string FrameKey = @"Software\Microsoft\Windows\DWM";
    private const string ShellKey = @"Software\Microsoft\Windows\CurrentVersion\Explorer\Accent";
    private const string DesktopKey = @"Control Panel\Desktop";
    private const string AutomaticValue = "AutoColorization";
    private const string FrameValue = "AccentColor";
    private const byte Opaque = 0xFF;
    private const byte Glass = 0xC4;

    public string Current
    {
        get
        {
            return UserRegistry.Read(FrameKey, FrameValue) is int value ? AccentPalette.ToHex(unchecked((uint)value)) : "";
        }
    }

    public bool FollowsWallpaper
    {
        get
        {
            return UserRegistry.Read(DesktopKey, AutomaticValue) is 1;
        }
        set
        {
            WriteAutomatic(value);
            Announce();
        }
    }

    public void Set(string color)
    {
        var palette = AccentPalette.Create(color) ?? throw new InvalidOperationException(T("Use a color in the format #RRGGBB, like #3FA2F7."));
        WriteAutomatic(false);
        using (var key = Registry.CurrentUser.CreateSubKey(ShellKey))
        {
            key.SetValue("AccentPalette", palette.ToBytes(), RegistryValueKind.Binary);
            Write(key, "AccentColorMenu", palette.GetBlueGreenRed(AccentPalette.MainIndex, Opaque));
            Write(key, "StartColorMenu", palette.GetBlueGreenRed(AccentPalette.MainIndex + 1, Opaque));
        }
        using (var key = Registry.CurrentUser.CreateSubKey(FrameKey))
        {
            Write(key, FrameValue, palette.GetBlueGreenRed(AccentPalette.MainIndex, Opaque));
            Write(key, "ColorizationColor", palette.GetRedGreenBlue(AccentPalette.MainIndex, Glass));
            Write(key, "ColorizationAfterglow", palette.GetRedGreenBlue(AccentPalette.MainIndex, Glass));
        }
        Announce();
    }

    private static void WriteAutomatic(bool isOn)
    {
        UserRegistry.Write(DesktopKey, AutomaticValue, isOn ? 1 : 0);
    }

    private static void Write(RegistryKey key, string name, uint value) => key.SetValue(name, unchecked((int)value), RegistryValueKind.DWord);

    private static void Announce() => SettingsBroadcast.Announce(SettingsBroadcast.Colors);
}
