namespace AuraDock.UseCases.Computer.Connectivity.Wireless;

public interface IWirelessNetworks
{
    Task<WirelessScan> ScanAsync();
    // Without a password, the one that Windows already knows is used.
    Task<WirelessResult> ConnectAsync(string name, string? password);
    Task DisconnectAsync();
}
