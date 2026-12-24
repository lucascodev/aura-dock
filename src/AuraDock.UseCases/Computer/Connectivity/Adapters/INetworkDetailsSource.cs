namespace AuraDock.UseCases.Computer.Connectivity.Adapters;

public interface INetworkDetailsSource
{
    NetworkDetails? Read();
}
