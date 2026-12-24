using Microsoft.Win32;

namespace AuraDock.Infrastructure.Common.Settings;

// The part of the registry that belongs to the user and needs no administrator.
internal static class UserRegistry
{
    public static object? Read(string key, string name)
    {
        using var opened = Registry.CurrentUser.OpenSubKey(key);
        return opened?.GetValue(name);
    }

    public static void Write(string key, string name, int value)
    {
        using var opened = Registry.CurrentUser.CreateSubKey(key);
        opened.SetValue(name, value, RegistryValueKind.DWord);
    }

    public static void Write(string key, string name, string value)
    {
        using var opened = Registry.CurrentUser.CreateSubKey(key);
        opened.SetValue(name, value);
    }
}
