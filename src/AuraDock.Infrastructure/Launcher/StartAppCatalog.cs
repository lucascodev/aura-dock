using AuraDock.UseCases.Launcher;

namespace AuraDock.Infrastructure.Launcher;

public sealed class StartAppCatalog : IInstalledApps
{
    private const string AppsFolder = "shell:AppsFolder";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);
    private IReadOnlyList<InstalledApp> apps = [];
    private DateTime readAt;

    public IReadOnlyList<InstalledApp> GetAll()
    {
        if (DateTime.UtcNow - readAt < CacheDuration) return apps;
        apps = ReadApps();
        readAt = DateTime.UtcNow;
        return apps;
    }

    public string GetProcessName(InstalledApp app)
    {
        const string updater = "Update";
        var path = ReadLinkTarget(app.Target[(AppsFolder.Length + 1)..]);
        var name = Path.GetFileNameWithoutExtension(path ?? "");
        // Self-updating apps point their shortcut to a launcher instead of the app itself.
        return name.Length == 0 || name.Equals(updater, StringComparison.OrdinalIgnoreCase) ? app.Name : name;
    }

    public string? FindTarget(string name) => Find(name) ?? FindAfterRefresh(name);

    private string? FindAfterRefresh(string name)
    {
        GetAll();
        return Find(name);
    }

    private string? Find(string name) =>
        apps.FirstOrDefault(app => app.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase))?.Target;

    private static string? ReadLinkTarget(string id)
    {
        var type = Type.GetTypeFromProgID("Shell.Application");
        if (type is null) return null;
        dynamic shell = Activator.CreateInstance(type)!;
        dynamic? item = shell.NameSpace(AppsFolder).ParseName(id);
        return item?.ExtendedProperty("System.Link.TargetParsingPath") as string;
    }

    private static List<InstalledApp> ReadApps()
    {
        var result = new List<InstalledApp>();
        var type = Type.GetTypeFromProgID("Shell.Application");
        if (type is null) return result;

        dynamic shell = Activator.CreateInstance(type)!;
        foreach (dynamic item in shell.NameSpace(AppsFolder).Items())
        {
            result.Add(new InstalledApp((string)item.Name, $@"{AppsFolder}\{(string)item.Path}"));
        }
        return [.. result.OrderBy(app => app.Name, StringComparer.CurrentCultureIgnoreCase)];
    }
}
