using System.Net.NetworkInformation;
using AuraDock.Infrastructure.Common.Processes;
using AuraDock.UseCases.Computer.Connectivity.Vpn;

namespace AuraDock.Infrastructure.Computer.Connectivity;

public sealed class VpnConnections : IVpnConnections
{
    private const string PhoneBookPath = @"Microsoft\Network\Connections\Pbk\rasphone.pbk";

    public IReadOnlyList<VpnConnection> GetAll()
    {
        var active = NetworkInterface.GetAllNetworkInterfaces()
            .Where(adapter => adapter.OperationalStatus == OperationalStatus.Up)
            .Select(adapter => adapter.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        return new[] { Environment.SpecialFolder.ApplicationData, Environment.SpecialFolder.CommonApplicationData }
            .Select(folder => Path.Combine(Environment.GetFolderPath(folder), PhoneBookPath))
            .Where(File.Exists)
            .SelectMany(file => PhoneBook.ReadNames(File.ReadLines(file)))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(name => new VpnConnection(name, active.Contains(name)))
            .ToList();
    }

    public Task ConnectAsync(string name) => SystemProgram.RunAsync(SystemProgram.GetPath("rasphone.exe"), "-d", name);

    public Task DisconnectAsync(string name) => SystemProgram.RunAsync(SystemProgram.GetPath("rasdial.exe"), name, "/disconnect");
}
