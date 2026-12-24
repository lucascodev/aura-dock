using System.Reflection;

namespace AuraDock.Desktop.Shell;

internal static class AppVersion
{
    // The build may add the code of the commit after a plus sign.
    public static string Current { get; } =
        typeof(AppVersion).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0] ?? "";
}
