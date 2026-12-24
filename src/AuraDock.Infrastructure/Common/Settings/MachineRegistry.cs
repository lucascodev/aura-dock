using Microsoft.Win32;

namespace AuraDock.Infrastructure.Common.Settings;

// Only for reading, because writing here needs an administrator.
internal static class MachineRegistry
{
    public static object? Read(string key, string name)
    {
        using var opened = Registry.LocalMachine.OpenSubKey(key);
        return opened?.GetValue(name);
    }
}
