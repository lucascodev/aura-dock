namespace AuraDock.UseCases.Computer.Connectivity.Wireless;

public sealed record WirelessScan(WirelessAccess Access, IReadOnlyList<WirelessNetwork> Networks);
