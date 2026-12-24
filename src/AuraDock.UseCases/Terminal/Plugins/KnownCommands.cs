using AuraDock.UseCases.Terminal.Commands;
using AuraDock.UseCases.Terminal.Shells;

namespace AuraDock.UseCases.Terminal.Plugins;

public sealed class KnownCommands(ICommandCatalog catalog)
{
    // Learned from what worked before, which includes functions of the user and programs inside Linux.
    private readonly Dictionary<string, HashSet<string>> learned = [];

    public bool Contains(string name, TerminalProfile profile) =>
        ShellWords.Get(profile.Shell).Contains(name, StringComparer.OrdinalIgnoreCase)
        || (learned.TryGetValue(profile.Id, out var worked) && worked.Contains(name))
        || (!profile.IsLinux && profile.Shell != ShellKind.Other && catalog.GetPrograms().Contains(Path.GetFileName(name)));

    public void Learn(CommandRecord record, TerminalProfile profile)
    {
        if (record.ExitCode != 0) return;
        foreach (var token in CommandTokenizer.Read(record.Text, profile.Shell).Where(token => token.Kind == TokenKind.Command))
        {
            if (!learned.TryGetValue(profile.Id, out var worked)) learned[profile.Id] = worked = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            worked.Add(record.Text.Substring(token.Start, token.Length));
        }
    }

    public IEnumerable<string> GetAll(TerminalProfile profile)
    {
        // The first of two equally close names wins, so the most used tools come first.
        IEnumerable<string> names = CommonTools.Names.Concat(ShellWords.Get(profile.Shell));
        if (learned.TryGetValue(profile.Id, out var worked)) names = names.Concat(worked);
        return profile.IsLinux ? names : names.Concat(catalog.GetPrograms());
    }
}
