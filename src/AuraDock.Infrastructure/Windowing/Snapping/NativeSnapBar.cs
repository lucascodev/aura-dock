using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Common.Settings;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Shell;
using AuraDock.UseCases.Windowing.Snapping;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Windowing.Snapping;

// The original choice is kept in a file, so it comes back even if Aura Dock was closed by force before.
public sealed class NativeSnapBar(ConfigurationFolder folder) : INativeSnapBar
{
    private const string KeyName = @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced";
    private const string ValueName = "EnableSnapBar";
    private const string DesktopKeyName = @"Control Panel\Desktop";
    private const uint SetDockMoving = 0x0091;
    private const string Missing = "missing";

    public void Disable() => Try(() =>
    {
        SetDocking(false);
        using var key = Registry.CurrentUser.CreateSubKey(KeyName);
        var current = key.GetValue(ValueName) as int?;
        if (!File.Exists(folder.NativeSnapBarFile))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(folder.NativeSnapBarFile)!);
            File.WriteAllText(folder.NativeSnapBarFile, current?.ToString() ?? Missing);
        }
        if (current == 0) return;
        key.SetValue(ValueName, 0, RegistryValueKind.DWord);
        Announce();
    });

    public void Restore() => Try(() =>
    {
        SetDocking(IsDockingWanted());
        if (!File.Exists(folder.NativeSnapBarFile)) return;
        using (var key = Registry.CurrentUser.CreateSubKey(KeyName))
        {
            if (int.TryParse(File.ReadAllText(folder.NativeSnapBarFile), out var original)) key.SetValue(ValueName, original, RegistryValueKind.DWord);
            else key.DeleteValue(ValueName, false);
        }
        File.Delete(folder.NativeSnapBarFile);
        Announce();
    });

    // Explorer only reads the choice above when it starts. This one stops at once what happens on the edges while a window is dragged.
    // It is not saved in Windows, so it lasts at most until the user signs out.
    private void SetDocking(bool isOn)
    {
        if (!User32.SystemParametersInfoW(SetDockMoving, 0, isOn ? 1 : 0, 0)) folder.Log("Encaixe do Windows: o sistema recusou a mudança");
    }

    private static bool IsDockingWanted()
    {
        return UserRegistry.Read(DesktopKeyName, "DockMoving") as string != "0";
    }

    private static void Announce() =>
        SettingsBroadcast.Announce(SettingsBroadcast.Taskbar);

    private void Try(Action change)
    {
        try
        {
            change();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or System.Security.SecurityException)
        {
            folder.Log($"Barra de encaixe do Windows: {exception.Message}");
        }
    }
}
