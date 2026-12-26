using AuraDock.Domain.Docking;
using AuraDock.UseCases.Launcher;

namespace AuraDock.UseCases.Docking;

public sealed class PinToDock(IDockEntryRepository repository, IInstalledApps installedApps)
{
    public bool CanPin(InstalledApp app) => OwnApps.Find(app.Target) is not { } own || OwnApps.GetDockKind(own) is not null;

    public bool IsPinned(InstalledApp app) => repository.LoadDefinitions().Any(item => GetOwnKind(app) is { } kind ? item.Kind == kind : item.StartApp == app.Name);

    public bool IsPinned(DockEntry entry) => repository.LoadDefinitions().Any(item => IsSame(item, entry));

    public void Execute(InstalledApp app)
    {
        if (!IsPinned(app)) Insert(CreateItem(app));
    }

    public void Execute(DockEntry running)
    {
        if (!IsPinned(running)) Insert(CreateItem(running));
    }

    public void Remove(DockEntry entry) => repository.Save(repository.LoadDefinitions().Where(item => !IsSame(item, entry)).ToList());

    public DockItemDefinition CreateItem(InstalledApp app) => GetOwnKind(app) is { } kind
        ? new() { Kind = kind, Name = app.Name }
        : new() { Name = app.Name, StartApp = app.Name, Process = installedApps.GetProcessName(app) };

    // The Start menu entry survives updates that move the program to another folder, so it is preferred over the path.
    private DockItemDefinition CreateItem(DockEntry running)
    {
        var installed = installedApps.GetAll()
            .OrderByDescending(app => app.Name.Equals(running.Name, StringComparison.CurrentCultureIgnoreCase))
            .FirstOrDefault(app => app.Target == running.Target || running.IsSameApp(DockEntry.ForTarget(app.Name, app.Target) with { ProcessName = installedApps.GetProcessName(app) }));
        return installed is null
            ? new DockItemDefinition { Name = running.Name, Process = running.ProcessName, Path = running.Target }
            : new DockItemDefinition { Name = installed.Name, StartApp = installed.Name, Process = running.ProcessName };
    }

    private static DockEntryKind? GetOwnKind(InstalledApp app) => OwnApps.Find(app.Target) is { } own ? OwnApps.GetDockKind(own) : null;

    private void Insert(DockItemDefinition item) => repository.Save(DockItemList.Insert(repository.LoadDefinitions(), item));

    // Sites installed as apps are saved with the same process, and only the target tells them apart.
    private bool IsSame(DockItemDefinition item, DockEntry entry) =>
        item.Kind == DockEntryKind.App && repository.Resolve(item) is { } pinned && pinned.IsSameApp(entry);
}
