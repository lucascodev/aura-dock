namespace AuraDock.UseCases.Launcher;

public sealed class AppsWithOwn(IInstalledApps installed) : IInstalledApps
{
    private const string Mark = " (Aura Dock)";

    // Windows has a terminal and a task manager too. With the same name, ours comes first and says whose it is.
    public IReadOnlyList<InstalledApp> GetAll()
    {
        var apps = installed.GetAll();
        var names = apps.Select(app => app.Name).ToHashSet(StringComparer.CurrentCultureIgnoreCase);
        return OwnApps.All
            .Select(app => (SortName: app.Name, App: names.Contains(app.Name) ? app with { Name = app.Name + Mark } : app))
            .Concat(apps.Select(app => (SortName: app.Name, App: app)))
            .OrderBy(item => item.SortName, StringComparer.CurrentCultureIgnoreCase)
            .Select(item => item.App)
            .ToList();
    }

    public string GetProcessName(InstalledApp app) => installed.GetProcessName(app);
}
