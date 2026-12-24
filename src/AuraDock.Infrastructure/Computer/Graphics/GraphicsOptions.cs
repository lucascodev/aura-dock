using AuraDock.Infrastructure.Common.Settings;
using AuraDock.UseCases.Computer.Graphics;
using AuraDock.UseCases.Launcher;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Computer.Graphics;

public sealed class GraphicsOptions(IAppTitleResolver titles) : IGraphicsOptions
{
    private const string KeyName = @"Software\Microsoft\DirectX\UserGpuPreferences";
    private const string ListValue = "DirectXUserGlobalSettings";
    private const string ChoiceName = "GpuPreference";

    public bool Get(GraphicsOption option) => SettingList.Get(Read(ListValue), GetName(option)) == "1";

    public void Set(GraphicsOption option, bool isOn) => Write(ListValue, GetName(option), isOn ? "1" : "0");

    public IReadOnlyList<AppGraphics> GetApps()
    {
        using var key = Registry.CurrentUser.OpenSubKey(KeyName);
        if (key is null) return [];
        return key.GetValueNames()
            .Where(name => name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
            .Select(path => new AppGraphics(path, titles.Resolve(path), int.TryParse(SettingList.Get(Read(path), ChoiceName), out var choice) ? (GraphicsChoice)choice : GraphicsChoice.Automatic))
            .OrderBy(app => app.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    public void SetApp(string path, GraphicsChoice choice) => Write(path, ChoiceName, ((int)choice).ToString());

    public void RemoveApp(string path)
    {
        using var key = Registry.CurrentUser.OpenSubKey(KeyName, true);
        key?.DeleteValue(path, false);
    }

    private static string Read(string value)
    {
        return UserRegistry.Read(KeyName, value) as string ?? "";
    }

    private static void Write(string value, string name, string content)
    {
        using var key = Registry.CurrentUser.CreateSubKey(KeyName);
        key.SetValue(value, SettingList.Set(key.GetValue(value) as string ?? "", name, content));
    }

    private static string GetName(GraphicsOption option) => option == GraphicsOption.WindowedGames ? "SwapEffectUpgradeEnable" : "VRROptimizeEnable";
}
