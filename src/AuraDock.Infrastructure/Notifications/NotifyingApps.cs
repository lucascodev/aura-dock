using AuraDock.Infrastructure.Common.Settings;
using AuraDock.UseCases.Launcher;
using AuraDock.UseCases.Notifications;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Notifications;

// Windows keeps one entry for each app that has already sent something.
public sealed class NotifyingApps(IInstalledApps installedApps) : INotifyingApps
{
    private const string SettingsKey = @"Software\Microsoft\Windows\CurrentVersion\Notifications\Settings";
    private const string NamesKey = @"Software\Classes\AppUserModelId\";
    private const string EnabledValue = "Enabled";
    private const string AppsFolder = @"shell:AppsFolder\";

    public IReadOnlyList<NotifyingApp> GetAll()
    {
        using var settings = Registry.CurrentUser.OpenSubKey(SettingsKey);
        if (settings is null) return [];
        var installed = installedApps.GetAll()
            .GroupBy(app => app.Target, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.First().Name, StringComparer.OrdinalIgnoreCase);
        return settings.GetSubKeyNames()
            .Select(id => (Id: id, Name: installed.GetValueOrDefault(AppsFolder + id) ?? ReadDeclaredName(id)))
            // What has no name belongs to parts of Windows that the user never sees.
            .Where(app => app.Name is not null)
            .Select(app => new NotifyingApp(app.Id, app.Name!, IsEnabled(app.Id)))
            .DistinctBy(app => app.Id)
            .OrderBy(app => app.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    public bool IsEnabled(string id)
    {
        return UserRegistry.Read($@"{SettingsKey}\{id}", EnabledValue) is not 0;
    }

    public void SetEnabled(string id, bool isEnabled)
    {
        UserRegistry.Write($@"{SettingsKey}\{id}", EnabledValue, isEnabled ? 1 : 0);
    }

    private static string? ReadDeclaredName(string id)
    {
        return UserRegistry.Read(NamesKey + id, "DisplayName") is string { Length: > 0 } name && !name.StartsWith('@') && !name.StartsWith("ms-resource", StringComparison.OrdinalIgnoreCase) ? name : null;
    }
}
