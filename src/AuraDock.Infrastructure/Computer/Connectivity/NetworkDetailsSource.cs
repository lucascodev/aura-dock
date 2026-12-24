using System.Net.NetworkInformation;
using System.Net.Sockets;
using AuraDock.UseCases.Computer.Connectivity.Adapters;

namespace AuraDock.Infrastructure.Computer.Connectivity;

public sealed class NetworkDetailsSource : INetworkDetailsSource
{
    public NetworkDetails? Read()
    {
        var adapter = NetworkInterface.GetAllNetworkInterfaces().FirstOrDefault(IsConnected);
        if (adapter is null) return null;
        var properties = adapter.GetIPProperties();
        return new NetworkDetails(
            adapter.Description,
            string.Join(", ", properties.UnicastAddresses.Where(address => address.Address.AddressFamily == AddressFamily.InterNetwork).Select(address => address.Address)),
            string.Join(", ", properties.GatewayAddresses.Where(gateway => gateway.Address.AddressFamily == AddressFamily.InterNetwork).Select(gateway => gateway.Address)),
            string.Join(", ", properties.DnsAddresses.Where(address => address.AddressFamily == AddressFamily.InterNetwork)),
            string.Join("-", adapter.GetPhysicalAddress().GetAddressBytes().Select(part => part.ToString("X2"))),
            adapter.Speed);
    }

    private static bool IsConnected(NetworkInterface adapter) =>
        adapter.OperationalStatus == OperationalStatus.Up
        && adapter.NetworkInterfaceType is not (NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel)
        && adapter.GetIPProperties().GatewayAddresses.Any(gateway => gateway.Address.AddressFamily == AddressFamily.InterNetwork && !gateway.Address.Equals(System.Net.IPAddress.Any));
}
