using AuraDock.Domain.Files.Places;

namespace AuraDock.UseCases.Terminal.Shells;

// The same folder as the file manager, the shell and its commands write it.
public static class ShellFolder
{
    // PowerShell also ends a text with the curved quotes.
    private const string PowerShellQuotes = "'\u2018\u2019\u201A\u201B";

    // Null when this shell cannot reach the folder.
    public static string? FromWindows(TerminalProfile profile, string path)
    {
        if (!LocationPath.AcceptsFiles(path)) return null;
        if (!profile.IsLinux) return profile.Shell == ShellKind.Cmd && path.StartsWith(@"\\", StringComparison.Ordinal) ? null : path;
        if (!LocationPath.IsLinux(path)) return null;
        var (distribution, folder) = LocationPath.ToLinux(path);
        return distribution.Equals(profile.Distribution, StringComparison.OrdinalIgnoreCase) ? folder : null;
    }

    public static string ToWindows(TerminalProfile profile, string folder) =>
        profile.IsLinux ? $@"{LocationPath.Linux}\{profile.Distribution}{folder.Replace('/', '\\')}" : folder;

    public static bool Same(string first, string second)
    {
        var comparison = first.StartsWith('/') ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
        return Trim(first).Equals(Trim(second), comparison);
    }

    // The name of a folder can have almost any character, and must never become another command.
    // Null when the folder cannot be written safely in this shell.
    public static string? CreateCommand(ShellKind shell, string folder)
    {
        if (folder.Length == 0 || folder.Any(char.IsControl)) return null;
        return shell switch
        {
            ShellKind.PowerShell => $"Set-Location -LiteralPath '{string.Concat(folder.Select(character => PowerShellQuotes.Contains(character) ? $"{character}{character}" : $"{character}"))}'",
            // The space keeps the command out of the history of the shell.
            ShellKind.Bash => $" cd -- '{folder.Replace("'", @"'\''")}'",
            // Between quotes, this shell still replaces the names of variables.
            ShellKind.Cmd when folder.IndexOfAny(['"', '%']) < 0 => $"cd /d \"{folder}\"",
            _ => null
        };
    }

    private static string Trim(string folder) => folder.TrimEnd('\\', '/');
}
