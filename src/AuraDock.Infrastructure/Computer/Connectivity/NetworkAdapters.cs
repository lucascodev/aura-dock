using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Common.Processes;
using AuraDock.Infrastructure.Common.Settings;
using AuraDock.Infrastructure.Native.Networking;
using AuraDock.UseCases.Computer.Connectivity.Adapters;
using Microsoft.CSharp.RuntimeBinder;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Computer.Connectivity;

public sealed class NetworkAdapters : INetworkAdapters
{
    private const string InterfacesKey = @"SYSTEM\CurrentControlSet\Services\Tcpip\Parameters\Interfaces\";
    private static string Problem => T("The network could not be changed.");
    private const int PublicCategory = 0;
    private static readonly Guid NetworkList = new("DCB00C01-570F-4A9B-8D69-199FDBA5723B");

    public IReadOnlyList<AdapterSettings> GetConnected()
    {
        var categories = ReadCategories();
        return NetworkInterface.GetAllNetworkInterfaces()
            .Where(adapter => adapter.OperationalStatus == OperationalStatus.Up && adapter.NetworkInterfaceType is not (NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel))
            .Select(adapter => Read(adapter, categories))
            .OfType<AdapterSettings>()
            .ToList();
    }

    public async Task FlushDnsAsync()
    {
        if (await SystemProgram.RunAsync(SystemProgram.GetPath("ipconfig.exe"), "/flushdns") != 0) throw new InvalidOperationException(T("The DNS cache could not be cleared."));
    }

    public Task SetDnsAsync(AdapterSettings adapter, IReadOnlyList<string> servers) => Elevation.RunScriptAsync($"{CreateDnsCommand(adapter, servers)}; Clear-DnsClientCache", Problem);

    public Task FixAddressAsync(AdapterSettings adapter, string address)
    {
        if (AddressRules.FindProblem(address, adapter.Mask, adapter.Gateway) is { } problem) throw new InvalidOperationException(problem);
        // The servers that came from the router stop coming with a fixed address.
        return Elevation.RunScriptAsync(
            $"{CreateNetworkCommand($"set address name={adapter.Index} source=static address={address} mask={adapter.Mask} gateway={adapter.Gateway}")}; {CreateDnsCommand(adapter, adapter.DnsServers)}",
            Problem);
    }

    public Task UseAutomaticAddressAsync(AdapterSettings adapter) => Elevation.RunScriptAsync(
        $"{CreateNetworkCommand($"set address name={adapter.Index} source=dhcp")}; {CreateDnsCommand(adapter, [])}",
        Problem);

    public Task SetPrivateAsync(AdapterSettings adapter, bool isPrivate) => Elevation.RunScriptAsync(
        $"Set-NetConnectionProfile -InterfaceIndex {adapter.Index} -NetworkCategory {(isPrivate ? "Private" : "Public")}",
        Problem);

    private static string CreateNetworkCommand(string arguments) => $"& '{SystemProgram.GetPath("netsh.exe")}' interface ipv4 {arguments} | Out-Null; if ($LASTEXITCODE -ne 0) {{ throw 'netsh' }}";

    private static string CreateDnsCommand(AdapterSettings adapter, IReadOnlyList<string> servers)
    {
        if (servers.Any(server => !AddressRules.IsAddress(server))) throw new InvalidOperationException(T("Type the servers like 1.1.1.1, 8.8.8.8."));
        return servers.Count == 0
            ? $"Set-DnsClientServerAddress -InterfaceIndex {adapter.Index} -ResetServerAddresses"
            : $"Set-DnsClientServerAddress -InterfaceIndex {adapter.Index} -ServerAddresses @({string.Join(',', servers.Select(server => $"'{server}'"))})";
    }

    private static AdapterSettings? Read(NetworkInterface adapter, Dictionary<string, int> categories)
    {
        var properties = adapter.GetIPProperties();
        var gateway = properties.GatewayAddresses.Select(item => item.Address).FirstOrDefault(address => address.AddressFamily == AddressFamily.InterNetwork && !address.Equals(IPAddress.Any));
        var own = properties.UnicastAddresses.FirstOrDefault(item => item.Address.AddressFamily == AddressFamily.InterNetwork);
        if (gateway is null || own is null || !adapter.Supports(NetworkInterfaceComponent.IPv4)) return null;
        var details = properties.GetIPv4Properties();
        return new AdapterSettings(
            details.Index,
            adapter.Name,
            own.Address.ToString(),
            own.IPv4Mask.ToString(),
            gateway.ToString(),
            details.IsDhcpEnabled,
            properties.DnsAddresses.Where(address => address.AddressFamily == AddressFamily.InterNetwork).Select(address => address.ToString()).ToList(),
            HasAutomaticDns(adapter.Id),
            categories.TryGetValue(adapter.Id, out var category) ? category != PublicCategory : null);
    }

    private static bool HasAutomaticDns(string id)
    {
        return MachineRegistry.Read(InterfacesKey + id, "NameServer") is not string { Length: > 0 };
    }

    private static Dictionary<string, int> ReadCategories()
    {
        var categories = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        try
        {
            dynamic list = Activator.CreateInstance(Type.GetTypeFromCLSID(NetworkList)!)!;
            foreach (object item in list.GetNetworkConnections())
            {
                var connection = (INetworkConnection)item;
                dynamic network = connection.GetNetwork();
                categories[connection.GetAdapterId().ToString("B")] = (int)network.GetCategory();
            }
        }
        catch (Exception exception) when (exception is COMException or RuntimeBinderException or InvalidCastException or ArgumentException)
        {
            // The rest of the page does not depend on this.
        }
        return categories;
    }
}
