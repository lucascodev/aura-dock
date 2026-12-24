namespace AuraDock.UseCases.Computer.Connectivity.Vpn;

// Windows keeps the VPN connections in a text file with one section for each.
public static class PhoneBook
{
    public static IReadOnlyList<string> ReadNames(IEnumerable<string> lines) => lines
        .Select(line => line.Trim())
        .Where(line => line.Length > 2 && line[0] == '[' && line[^1] == ']')
        .Select(line => line[1..^1])
        .ToList();
}
