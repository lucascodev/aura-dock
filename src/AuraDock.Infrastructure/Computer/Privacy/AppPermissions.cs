using AuraDock.Infrastructure.Common.Settings;
using AuraDock.Infrastructure.Windowing.Previews;
using AuraDock.UseCases.Computer.Privacy;
using AuraDock.UseCases.Launcher;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Computer.Privacy;

public sealed class AppPermissions(IInstalledApps installedApps, IAppTitleResolver titles) : IAppPermissions
{
    private const string Store = @"Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\";
    private const string Programs = "NonPackaged";
    private const string State = "Value";
    private const string Allowed = "Allow";
    private const string Denied = "Deny";
    private const int MaximumRecent = 6;

    private static readonly Dictionary<AppCapability, string> Keys = new()
    {
        [AppCapability.Camera] = "webcam",
        [AppCapability.Microphone] = "microphone",
        [AppCapability.Location] = "location",
        [AppCapability.Contacts] = "contacts",
        [AppCapability.Calendar] = "appointments",
        [AppCapability.ScreenCapture] = "graphicsCaptureProgrammatic"
    };

    public bool CanChange(AppCapability capability)
    {
        return MachineRegistry.Read(Store + Keys[capability], State) is not Denied;
    }

    public bool IsAllowed(AppCapability capability) => Read(Keys[capability]);

    public void Allow(AppCapability capability, bool isAllowed) => Write(Keys[capability], isAllowed);

    public bool AreProgramsAllowed(AppCapability capability) => Read($@"{Keys[capability]}\{Programs}");

    public void AllowPrograms(AppCapability capability, bool isAllowed) => Write($@"{Keys[capability]}\{Programs}", isAllowed);

    public bool IsAllowed(AppCapability capability, string app) => Read($@"{Keys[capability]}\{app}");

    public void Allow(AppCapability capability, string app, bool isAllowed) => Write($@"{Keys[capability]}\{app}", isAllowed);

    public IReadOnlyList<AppPermission> GetApps(AppCapability capability)
    {
        using var key = Registry.CurrentUser.OpenSubKey(Store + Keys[capability]);
        if (key is null) return [];
        var names = installedApps.GetAll()
            .GroupBy(app => ConsentPath.GetFamily(app.Target), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.First().Name, StringComparer.OrdinalIgnoreCase);
        // What is not in the list of apps belongs to parts of Windows that the user never opens.
        return key.GetSubKeyNames()
            .Where(id => id != Programs && names.ContainsKey(id))
            .Select(id => new AppPermission(id, names[id]))
            .OrderBy(app => app.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    public IReadOnlyList<RecentUse> GetRecentPrograms(AppCapability capability)
    {
        using var key = Registry.CurrentUser.OpenSubKey($@"{Store}{Keys[capability]}\{Programs}");
        if (key is null) return [];
        return key.GetSubKeyNames()
            .Select(name => ReadUse(key, name))
            .OfType<RecentUse>()
            .OrderByDescending(use => use.End ?? DateTime.MaxValue)
            .Take(MaximumRecent)
            .ToList();
    }

    private RecentUse? ReadUse(RegistryKey programs, string name)
    {
        using var key = programs.OpenSubKey(name);
        if (key?.GetValue("LastUsedTimeStart") is not long start || start <= 0) return null;
        var end = key.GetValue("LastUsedTimeStop") is long stop && stop > 0 ? DateTime.FromFileTime(stop) : (DateTime?)null;
        return new RecentUse(titles.Resolve(ConsentPath.Decode(name)), DateTime.FromFileTime(start), end);
    }

    private static bool Read(string path)
    {
        return UserRegistry.Read(Store + path, State) is null or Allowed;
    }

    private static void Write(string path, bool isAllowed)
    {
        using var key = Registry.CurrentUser.CreateSubKey(Store + path);
        key.SetValue(State, isAllowed ? Allowed : Denied);
    }
}
