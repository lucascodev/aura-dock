namespace AuraDock.UseCases.Computer.Connectivity.Adapters;

public sealed record NetworkDetails(string Adapter, string Address, string Gateway, string Dns, string PhysicalAddress, long BitsPerSecond);
