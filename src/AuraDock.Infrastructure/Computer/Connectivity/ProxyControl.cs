using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Computer.Connectivity.Adapters;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Computer.Connectivity;

public sealed class ProxyControl : IProxyControl
{
    private const string KeyName = @"Software\Microsoft\Windows\CurrentVersion\Internet Settings";
    private const string EnabledValue = "ProxyEnable";
    private const string AddressValue = "ProxyServer";
    private const string ExceptionsValue = "ProxyOverride";

    public ProxySettings Read()
    {
        using var key = Registry.CurrentUser.OpenSubKey(KeyName);
        return new ProxySettings(key?.GetValue(EnabledValue) is 1, key?.GetValue(AddressValue) as string ?? "", key?.GetValue(ExceptionsValue) as string ?? "");
    }

    public void Write(ProxySettings settings)
    {
        using (var key = Registry.CurrentUser.CreateSubKey(KeyName))
        {
            key.SetValue(EnabledValue, settings.IsEnabled ? 1 : 0, RegistryValueKind.DWord);
            key.SetValue(AddressValue, settings.Address);
            key.SetValue(ExceptionsValue, settings.Exceptions);
        }
        // Open apps only notice the change when Windows announces it.
        WinInet.InternetSetOptionW(0, WinInet.SettingsChanged, 0, 0);
        WinInet.InternetSetOptionW(0, WinInet.Refresh, 0, 0);
    }
}
