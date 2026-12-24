using System.Text.RegularExpressions;

namespace AuraDock.UseCases.Terminal.Plugins;

public static class DangerDetector
{
    private static readonly (Regex Pattern, string Warning)[] Rules =
    [
        Create(@"\brm\s+(-\w*\s+)*-\w*(r\w*f|f\w*r)\w*\s+(-\S+\s+)*([""']?(/|~|\*|\.|\$HOME|/mnt/\w|[a-z]:\\?)/?\*?[""']?)(\s|$)", T("Deletes a whole folder, without the Recycle Bin.")),
        Create(@"\b(remove-item|ri|rm|del|rd|rmdir)\b(?=.*\s-r(ecurse)?\b)(?=.*\s([""']?([a-z]:\\?|\\|\*|\.|~|\$HOME|\$env:\w+)\*?[""']?)(\s|$))", T("Deletes a whole folder, without the Recycle Bin.")),
        Create(@"\b(rd|rmdir|del|erase)\s+(/\w\s+)*/s\b", T("Deletes the folder and everything inside it, without the Recycle Bin.")),
        Create(@"^\s*format(\.com)?\s+[a-z]:|\bformat-volume\b|\bclear-disk\b|\bmkfs(\.\w+)?\b", T("Deletes all the content of the disk.")),
        Create(@"\bdd\s+.*\bof=/dev/", T("Writes directly to the disk and may delete everything on it.")),
        Create(@"\bgit\s+push\b.*(\s--force(?!-with-lease)\b|\s-f\b)", T("Replaces the history on the server and may delete commits of other people. The option --force-with-lease is safer.")),
        Create(@"\bgit\s+reset\b.*\s--hard\b", T("Discards the changes that are not in a commit yet.")),
        Create(@"\bgit\s+clean\b.*\s-\w*f", T("Deletes files that are not in Git yet.")),
        Create(@"\bdocker\s+(system|volume)\s+prune\b.*(\s-a\b|\s--all\b|\s--volumes\b)|\bdocker\s+volume\s+prune\b", T("Deletes Docker data that is not in use now.")),
        Create(@"\bdrop\s+(database|table|schema)\b", T("Deletes data from the database.")),
        Create(@"\bwsl(\.exe)?\s+--unregister\b", T("Deletes the Linux distribution with all of its files.")),
        Create(@":\(\)\s*\{\s*:\|:&\s*\};:", T("Freezes the computer by creating processes without end."))
    ];

    public static string? GetWarning(string command) => Rules.FirstOrDefault(rule => rule.Pattern.IsMatch(command)).Warning;

    private static (Regex, string) Create(string pattern, string warning) => (new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100)), warning);
}
