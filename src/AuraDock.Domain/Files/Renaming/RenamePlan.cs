using AuraDock.Domain.Files.Places;

namespace AuraDock.Domain.Files.Renaming;

public static class RenamePlan
{
    // The names are the ones that each folder has now, with the ones of the items.
    public static IReadOnlyList<PlannedRename> Create(IReadOnlyList<FileItem> items, IRenameRule rule, IReadOnlyDictionary<string, IReadOnlySet<string>> namesByFolder)
    {
        var names = items.Select((item, position) => Apply(item, rule, position, items.Count)).ToList();
        var uses = items.Zip(names, (item, name) => GetKey(GetFolder(item), name.Full)).CountBy(key => key).ToDictionary();
        var leaving = items.Select(item => GetKey(GetFolder(item), item.Name)).ToHashSet();
        return items.Zip(names, (item, name) => new PlannedRename(item, name.Full, FindProblem(item, name))).ToList();

        RenameProblem FindProblem(FileItem item, (string Base, string Full) name)
        {
            if (name.Full == item.Name) return RenameProblem.None;
            if (name.Base.Trim().Length == 0 || !FileName.IsValid(name.Full)) return RenameProblem.InvalidName;
            var folder = GetFolder(item);
            var key = GetKey(folder, name.Full);
            if (uses[key] > 1) return RenameProblem.RepeatedName;
            return namesByFolder[folder].Contains(name.Full) && !leaving.Contains(key) ? RenameProblem.TakenName : RenameProblem.None;
        }
    }

    public static string GetFolder(FileItem item) => LocationPath.GetParent(item.FullPath)!;

    private static (string Base, string Full) Apply(FileItem item, IRenameRule rule, int position, int total)
    {
        var (name, extension) = FileName.Split(item.Name, item.IsFolder);
        var changed = rule.Apply(name, position, total);
        // An old name that Windows would not accept today is not a reason to change it.
        return changed == name ? (name, item.Name) : (changed, FileName.Clean(changed + extension));
    }

    // Windows does not tell apart capital letters in names.
    private static (string Folder, string Name) GetKey(string folder, string name) => (folder.ToUpperInvariant(), name.ToUpperInvariant());
}
