namespace AuraDock.UseCases.Computer.Connectivity.Adapters;

public interface INetworkAdapters
{
    IReadOnlyList<AdapterSettings> GetConnected();
    Task FlushDnsAsync();
    // These ask for permission of an administrator. No servers means the ones of the router.
    Task SetDnsAsync(AdapterSettings adapter, IReadOnlyList<string> servers);
    Task FixAddressAsync(AdapterSettings adapter, string address);
    Task UseAutomaticAddressAsync(AdapterSettings adapter);
    Task SetPrivateAsync(AdapterSettings adapter, bool isPrivate);
}
