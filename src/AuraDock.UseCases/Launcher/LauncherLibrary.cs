using AuraDock.Domain.Launcher;

namespace AuraDock.UseCases.Launcher;

public sealed class LauncherLibrary(IInstalledApps installedApps, ILauncherStateRepository repository)
{
    private LauncherState state = repository.Load();

    public LauncherSort Sort => state.Sort;

    public bool IsFavorite(InstalledApp app) => state.Favorites.Contains(app.Target);

    public bool IsHidden(InstalledApp app) => state.Hidden.Contains(app.Target);

    public IReadOnlyList<AppCategory> GetCategories() => installedApps.GetAll()
        .Where(app => !IsHidden(app))
        .Select(app => AppCategorizer.Categorize(app.Name))
        .Distinct()
        .Order()
        .ToList();

    public IReadOnlyList<LauncherGroup> GetGroups(LauncherFilter filter, string query, int frequentCount)
    {
        var all = installedApps.GetAll();
        if (query.Trim().Length > 0) return [new LauncherGroup("", InstalledAppSearch.Find(all, query))];
        if (filter.Kind == LauncherFilterKind.Hidden) return [new LauncherGroup("", SortApps(all.Where(IsHidden)))];

        var visible = all.Where(app => !IsHidden(app)).ToList();
        if (filter.Kind == LauncherFilterKind.Category)
        {
            return [new LauncherGroup("", SortApps(visible.Where(app => AppCategorizer.Categorize(app.Name) == filter.Category)))];
        }

        var groups = new List<LauncherGroup>();
        AddGroup(groups, "Favoritos", SortApps(visible.Where(IsFavorite)));
        if (state.Sort == LauncherSort.Name) AddGroup(groups, "Usados com frequência", GetFrequent(visible, frequentCount));
        var main = SortApps(visible.Where(app => AppCategorizer.Categorize(app.Name) != AppCategory.Documentation));
        groups.Add(new LauncherGroup(groups.Count > 0 ? "Todos os apps" : "", main));
        return groups;
    }

    public IReadOnlyList<InstalledApp> GetRecent(int count) => installedApps.GetAll()
        .Where(app => state.Usage.ContainsKey(app.Target))
        .OrderByDescending(app => state.Usage[app.Target].LastUsed)
        .Take(count)
        .ToList();

    public void RegisterLaunch(string target)
    {
        var launches = state.Usage.TryGetValue(target, out var usage) ? usage.Launches : 0;
        state.Usage[target] = new AppUsage(launches + 1, DateTime.Now);
        repository.Save(state);
    }

    public void SetSort(LauncherSort sort)
    {
        state = state with { Sort = sort };
        repository.Save(state);
    }

    public void ToggleFavorite(InstalledApp app) => Toggle(state.Favorites, app);

    public void ToggleHidden(InstalledApp app) => Toggle(state.Hidden, app);

    private void Toggle(HashSet<string> targets, InstalledApp app)
    {
        if (!targets.Remove(app.Target)) targets.Add(app.Target);
        repository.Save(state);
    }

    private List<InstalledApp> GetFrequent(IEnumerable<InstalledApp> apps, int count) => apps
        .Where(app => state.Usage.ContainsKey(app.Target) && !IsFavorite(app))
        .OrderByDescending(app => state.Usage[app.Target].Launches)
        .ThenByDescending(app => state.Usage[app.Target].LastUsed)
        .Take(count)
        .ToList();

    private List<InstalledApp> SortApps(IEnumerable<InstalledApp> apps) => state.Sort switch
    {
        LauncherSort.MostUsed => apps.OrderByDescending(app => state.Usage.GetValueOrDefault(app.Target)?.Launches ?? 0).ToList(),
        LauncherSort.Recent => apps.OrderByDescending(app => state.Usage.GetValueOrDefault(app.Target)?.LastUsed ?? DateTime.MinValue).ToList(),
        _ => apps.ToList()
    };

    private static void AddGroup(List<LauncherGroup> groups, string title, IReadOnlyList<InstalledApp> apps)
    {
        if (apps.Count > 0) groups.Add(new LauncherGroup(title, apps));
    }
}
