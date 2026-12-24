namespace AuraDock.UseCases.Computer.Connectivity.Adapters;

public interface INetworkMonitor
{
    NetworkStatus GetStatus();
}
