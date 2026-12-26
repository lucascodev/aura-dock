using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Windowing.Catalog;

internal static class StartAppName
{
    private const string AppsFolder = "shell:AppsFolder";

    // Empty when the Start menu does not have the app.
    public static string Read(string id)
    {
        try
        {
            var type = Type.GetTypeFromProgID("Shell.Application");
            if (type is null) return "";
            dynamic shell = Activator.CreateInstance(type)!;
            dynamic? item = shell.NameSpace(AppsFolder).ParseName(id);
            return item?.Name as string ?? "";
        }
        catch (Exception exception) when (exception is COMException or IOException or ArgumentException)
        {
            return "";
        }
    }
}
