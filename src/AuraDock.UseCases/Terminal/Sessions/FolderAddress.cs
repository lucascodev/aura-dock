namespace AuraDock.UseCases.Terminal.Sessions;

public static class FolderAddress
{
    private static readonly string[] LinuxServers = ["wsl.localhost", "wsl$"];

    // Any text that reaches the terminal can tell a folder, even from a server at the other side of a connection.
    // Just looking at a network folder sends the sign-in of the person to that computer, so only the ones of Linux in this PC are followed.
    public static bool IsTrusted(string folder)
    {
        if (folder.Any(char.IsControl) || folder.Contains('"')) return false;
        if (folder.Length < 2 || !IsBar(folder[0]) || !IsBar(folder[1])) return true;
        var server = folder[2..].Split('\\', '/')[0];
        return LinuxServers.Contains(server, StringComparer.OrdinalIgnoreCase);
    }

    private static bool IsBar(char character) => character is '\\' or '/';

    // Shells tell the current folder as file://computer/path, with special characters escaped.
    public static string Read(string address)
    {
        const string scheme = "file://";
        if (!address.StartsWith(scheme, StringComparison.OrdinalIgnoreCase)) return address;
        var path = address.IndexOf('/', scheme.Length);
        return path < 0 ? "" : Uri.UnescapeDataString(address[path..]);
    }
}
