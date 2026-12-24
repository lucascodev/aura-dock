using AuraDock.Infrastructure.Common.Settings;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Tasks;

internal static class GraphicsAdapters
{
    private const string DisplayClassKey = @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}";

    public static IReadOnlyList<string> GetNames()
    {
        using var key = Registry.LocalMachine.OpenSubKey(DisplayClassKey);
        if (key is null) return [];
        return key.GetSubKeyNames()
            .Where(name => name.Length == 4 && name.All(char.IsAsciiDigit))
            .Select(ReadName)
            .Where(name => name.Length > 0 && !name.Contains("Basic", StringComparison.OrdinalIgnoreCase) && !name.Contains("Virtual", StringComparison.OrdinalIgnoreCase))
            .Distinct()
            .ToList();
    }

    private static string ReadName(string subKey)
    {
        return MachineRegistry.Read($@"{DisplayClassKey}\{subKey}", "DriverDesc")?.ToString() ?? "";
    }
}
