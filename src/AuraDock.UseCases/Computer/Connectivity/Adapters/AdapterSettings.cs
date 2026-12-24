namespace AuraDock.UseCases.Computer.Connectivity.Adapters;

// The private profile is null when Windows did not identify the network yet.
public sealed record AdapterSettings(int Index, string Name, string Address, string Mask, string Gateway, bool HasAutomaticAddress, IReadOnlyList<string> DnsServers, bool HasAutomaticDns, bool? IsPrivate);
