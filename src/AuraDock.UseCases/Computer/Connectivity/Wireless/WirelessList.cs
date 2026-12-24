namespace AuraDock.UseCases.Computer.Connectivity.Wireless;

public static class WirelessList
{
    // The same network is seen once for each antenna, and the strongest one is the one that matters.
    public static IReadOnlyList<WirelessNetwork> Clean(IEnumerable<WirelessNetwork> networks) => networks
        .Where(network => network.Name.Length > 0)
        .GroupBy(network => network.Name)
        .Select(group => group.OrderByDescending(network => network.IsConnected).ThenByDescending(network => network.Bars).First())
        .OrderByDescending(network => network.IsConnected)
        .ThenByDescending(network => network.Bars)
        .ThenBy(network => network.Name, StringComparer.CurrentCultureIgnoreCase)
        .ToList();
}
