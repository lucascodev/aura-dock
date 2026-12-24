using AuraDock.Domain.Docking;

namespace AuraDock.UseCases.Launcher;

// The windows of Aura Dock, listed beside the installed apps.
public static class OwnApps
{
    private const string Prefix = "auradock:app/";

    public static IReadOnlyList<InstalledApp> All { get; } =
    [
        Create(OwnApp.Terminal, "Terminal"),
        Create(OwnApp.TaskManager, T("Task Manager")),
        Create(OwnApp.Files, T("Files")),
        Create(OwnApp.Settings, T("Settings")),
        Create(OwnApp.DockSettings, T("Aura Dock Preferences")),
        Create(OwnApp.Wallpapers, T("Wallpapers")),
        Create(OwnApp.Trash, T("Trash")),
        Create(OwnApp.About, T("About this PC"))
    ];

    public static OwnApp? Find(string target) =>
        target.StartsWith(Prefix, StringComparison.Ordinal) && Enum.TryParse<OwnApp>(target[Prefix.Length..], out var app) ? app : null;

    // Only some of them can stay in the dock.
    public static DockEntryKind? GetDockKind(OwnApp app) => app switch
    {
        OwnApp.Terminal => DockEntryKind.Terminal,
        OwnApp.Files => DockEntryKind.Files,
        OwnApp.Settings => DockEntryKind.Settings,
        OwnApp.Trash => DockEntryKind.RecycleBin,
        _ => null
    };

    private static InstalledApp Create(OwnApp app, string name) => new(name, Prefix + app);
}
