using System.Runtime.InteropServices;
using AuraDock.UseCases.Computer.Connectivity.Wireless;
using Windows.Devices.WiFi;
using Windows.Networking.Connectivity;
using Windows.Security.Credentials;

namespace AuraDock.Infrastructure.Computer.Connectivity;

public sealed class WirelessNetworks : IWirelessNetworks
{
    public async Task<WirelessScan> ScanAsync()
    {
        try
        {
            if (await WiFiAdapter.RequestAccessAsync() != WiFiAccessStatus.Allowed) return new WirelessScan(WirelessAccess.Denied, []);
            if (await FindAdapterAsync() is not { } adapter) return new WirelessScan(WirelessAccess.NoAdapter, []);
            await adapter.ScanAsync();
            var connected = (await adapter.NetworkAdapter.GetConnectedProfileAsync())?.ProfileName;
            return new WirelessScan(WirelessAccess.Allowed, WirelessList.Clean(adapter.NetworkReport.AvailableNetworks.Select(network => new WirelessNetwork(
                network.Ssid,
                network.SignalBars,
                IsProtected(network),
                network.Ssid == connected))));
        }
        catch (Exception exception) when (exception is COMException or UnauthorizedAccessException)
        {
            return new WirelessScan(exception is UnauthorizedAccessException ? WirelessAccess.Denied : WirelessAccess.NoAdapter, []);
        }
    }

    public async Task<WirelessResult> ConnectAsync(string name, string? password)
    {
        if (await FindAdapterAsync() is not { } adapter) return WirelessResult.Failed;
        var network = adapter.NetworkReport.AvailableNetworks.Where(candidate => candidate.Ssid == name).MaxBy(candidate => candidate.SignalBars);
        if (network is null) return WirelessResult.Failed;

        var result = password is null
            ? await adapter.ConnectAsync(network, WiFiReconnectionKind.Automatic)
            : await adapter.ConnectAsync(network, WiFiReconnectionKind.Automatic, new PasswordCredential { Password = password });
        if (result.ConnectionStatus == WiFiConnectionStatus.Success) return WirelessResult.Connected;
        var asksForPassword = result.ConnectionStatus == WiFiConnectionStatus.InvalidCredential || (password is null && IsProtected(network));
        return asksForPassword ? WirelessResult.NeedsPassword : WirelessResult.Failed;
    }

    public async Task DisconnectAsync() => (await FindAdapterAsync())?.Disconnect();

    private static async Task<WiFiAdapter?> FindAdapterAsync() => (await WiFiAdapter.FindAllAdaptersAsync()).FirstOrDefault();

    private static bool IsProtected(WiFiAvailableNetwork network) =>
        network.SecuritySettings.NetworkAuthenticationType is not (NetworkAuthenticationType.None or NetworkAuthenticationType.Open80211);
}
