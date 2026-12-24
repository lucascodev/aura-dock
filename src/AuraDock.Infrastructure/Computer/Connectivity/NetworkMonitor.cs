using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using AuraDock.UseCases.Computer.Connectivity.Adapters;
using Windows.Networking.Connectivity;

namespace AuraDock.Infrastructure.Computer.Connectivity;

public sealed class NetworkMonitor : INetworkMonitor
{
    public NetworkStatus GetStatus()
    {
        var active = NetworkInterface.GetAllNetworkInterfaces()
            .Where(adapter => adapter.OperationalStatus == OperationalStatus.Up && HasGateway(adapter) && GetKind(adapter) != NetworkKind.None)
            .OrderBy(GetKind)
            .FirstOrDefault();
        return active is null ? new NetworkStatus(NetworkKind.None, "") : new NetworkStatus(GetKind(active), GetProfileName());
    }

    private static bool HasGateway(NetworkInterface adapter) =>
        adapter.GetIPProperties().GatewayAddresses.Any(gateway => !gateway.Address.Equals(System.Net.IPAddress.Any));

    private static NetworkKind GetKind(NetworkInterface adapter) => adapter.NetworkInterfaceType switch
    {
        NetworkInterfaceType.Ethernet or NetworkInterfaceType.GigabitEthernet or NetworkInterfaceType.FastEthernetT => NetworkKind.Ethernet,
        NetworkInterfaceType.Wireless80211 => NetworkKind.Wireless,
        _ => NetworkKind.None
    };

    private static string GetProfileName()
    {
        try
        {
            return NetworkInformation.GetInternetConnectionProfile()?.ProfileName ?? "";
        }
        catch (Exception exception) when (exception is COMException or UnauthorizedAccessException)
        {
            return "";
        }
    }
}
