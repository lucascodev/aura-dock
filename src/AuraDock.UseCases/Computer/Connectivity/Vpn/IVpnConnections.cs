namespace AuraDock.UseCases.Computer.Connectivity.Vpn;

public interface IVpnConnections
{
    IReadOnlyList<VpnConnection> GetAll();
    // The user name and password are asked by Windows in its own window.
    Task ConnectAsync(string name);
    Task DisconnectAsync(string name);
}
