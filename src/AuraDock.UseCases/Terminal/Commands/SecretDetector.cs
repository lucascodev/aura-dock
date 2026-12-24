using System.Text.RegularExpressions;

namespace AuraDock.UseCases.Terminal.Commands;

// Commands with passwords and keys are never written to the history file.
public static partial class SecretDetector
{
    public static bool HasSecret(string command) => Assignment().IsMatch(command) || KnownKeys().IsMatch(command) || Options().IsMatch(command);

    [GeneratedRegex(@"(pass(word|wd)?|senha|secret|token|api[-_]?key|credential|authorization)[\w-]*[""']?\s*[=:\s]\s*[""']?\S{3,}", RegexOptions.IgnoreCase)]
    private static partial Regex Assignment();

    [GeneratedRegex(@"\b(gh[pousr]_\w{20,}|github_pat_\w{20,}|sk-[\w-]{20,}|AKIA[0-9A-Z]{16}|xox[abpr]-[\w-]{10,}|eyJ[\w-]{10,}\.[\w-]{10,})|://[^/\s:@]+:[^/\s@]+@")]
    private static partial Regex KnownKeys();

    // Programs that receive the password in a short option or right after the name of the user.
    [GeneratedRegex(@"\b(mysql\w*|mariadb\w*|sshpass|docker(\.exe)?\s+login|podman\s+login|redis-cli|mongo\w*)\b.*\s-(p|a)\s*\S|\bcurl\b.*\s(-u|--user)\s*\S+:\S|\bnet1?(\.exe)?\s+user\s+\S+\s+[^/\s]|\bbearer\s+\S{8,}|\bConvertTo-SecureString\b|\bcmdkey\b.*/pass|PRIVATE KEY", RegexOptions.IgnoreCase)]
    private static partial Regex Options();
}
