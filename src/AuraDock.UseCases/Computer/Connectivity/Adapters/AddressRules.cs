using System.Net;
using System.Net.Sockets;

namespace AuraDock.UseCases.Computer.Connectivity.Adapters;

public static class AddressRules
{
    private const int Parts = 4;

    // Four numbers are required, because 10.1 would also be accepted by .NET.
    public static bool IsAddress(string text) =>
        text.Split('.').Length == Parts && text.All(character => char.IsAsciiDigit(character) || character == '.') && IPAddress.TryParse(text, out var address) && address.AddressFamily == AddressFamily.InterNetwork;

    public static string? FindProblem(string address, string mask, string gateway)
    {
        if (!IsAddress(address)) return T("Type an address like 192.168.0.50.");
        if (!IsAddress(mask) || !IsAddress(gateway)) return T("The mask and the router of the current connection could not be read.");
        if (address == gateway) return T("This is the address of the router.");
        var (own, network, router) = (ToNumber(address), ToNumber(mask), ToNumber(gateway));
        if ((own & network) != (router & network)) return T($"The address must be on the same network as the router ({gateway}).");
        return (own & ~network) == 0 || (own & ~network) == ~network ? T("This address is reserved by the network.") : null;
    }

    public static IReadOnlyList<string> ReadServers(string text) => text.Split([',', ';', ' '], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static uint ToNumber(string address) => IPAddress.Parse(address).GetAddressBytes().Aggregate(0u, (number, part) => (number << 8) | part);
}
