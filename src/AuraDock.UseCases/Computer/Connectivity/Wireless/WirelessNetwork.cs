namespace AuraDock.UseCases.Computer.Connectivity.Wireless;

// Bars go from 0 to 4.
public sealed record WirelessNetwork(string Name, int Bars, bool IsProtected, bool IsConnected);
