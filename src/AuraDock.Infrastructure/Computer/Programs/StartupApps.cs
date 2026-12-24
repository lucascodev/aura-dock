using AuraDock.Infrastructure.Common.Settings;
using AuraDock.UseCases.Computer.Programs;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Computer.Programs;

public sealed class StartupApps : IStartupApps
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ApprovedKey = @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\";
    private const string OwnName = "AuraDock";
    private const byte EnabledState = 2;
    private const byte DisabledState = 3;

    public bool StartsAuraDock
    {
        get
        {
            return UserRegistry.Read(RunKey, OwnName) is not null && IsEnabled("Run", OwnName);
        }
        set
        {
            using var key = Registry.CurrentUser.CreateSubKey(RunKey);
            if (!value)
            {
                key.DeleteValue(OwnName, false);
                return;
            }
            key.SetValue(OwnName, $"\"{Environment.ProcessPath}\"");
            Approve("Run", OwnName, true);
        }
    }

    public IReadOnlyList<StartupApp> GetAll() =>
        ReadRegistry().Concat(ReadFolder()).Where(app => app.Id != OwnName).OrderBy(app => app.Name, StringComparer.CurrentCultureIgnoreCase).ToList();

    // The same mark used by the Task Manager of Windows: nothing is uninstalled and it can be turned on again.
    public void SetEnabled(StartupApp app, bool isEnabled) => Approve(app.IsShortcut ? "StartupFolder" : "Run", app.Id, isEnabled);

    private static List<StartupApp> ReadRegistry()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKey);
        if (key is null) return [];
        return key.GetValueNames()
            .Where(name => name.Length > 0)
            .Select(name => new StartupApp(name, name, key.GetValue(name)?.ToString() ?? "", false, IsEnabled("Run", name)))
            .ToList();
    }

    private static IEnumerable<StartupApp> ReadFolder()
    {
        var folder = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
        if (!Directory.Exists(folder)) return [];
        return Directory.EnumerateFiles(folder)
            .Where(path => !Path.GetFileName(path).Equals("desktop.ini", StringComparison.OrdinalIgnoreCase))
            .Select(path => new StartupApp(Path.GetFileName(path), Path.GetFileNameWithoutExtension(path), path, true, IsEnabled("StartupFolder", Path.GetFileName(path))));
    }

    private static bool IsEnabled(string group, string name)
    {
        return UserRegistry.Read(ApprovedKey + group, name) is not byte[] { Length: > 0 } state || state[0] % 2 == 0;
    }

    private static void Approve(string group, string name, bool isEnabled)
    {
        using var key = Registry.CurrentUser.CreateSubKey(ApprovedKey + group);
        var state = new byte[12];
        state[0] = isEnabled ? EnabledState : DisabledState;
        if (!isEnabled) BitConverter.GetBytes(DateTime.Now.ToFileTime()).CopyTo(state, 4);
        key.SetValue(name, state, RegistryValueKind.Binary);
    }
}
