using AuraDock.Domain.Files.Places;

namespace AuraDock.Domain.Files.Renaming;

public static class RenameSteps
{
    private const char Separator = '\\';

    // The deepest folders go first, because renaming a folder changes the path of what is inside it.
    public static IReadOnlyList<RenameStep> Create(IReadOnlyList<PlannedRename> plan, string temporarySuffix) =>
        plan.Where(rename => rename.HasChange)
            .GroupBy(rename => RenamePlan.GetFolder(rename.Item), StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(folder => folder.Key.TrimEnd(Separator).Count(character => character == Separator))
            .SelectMany(folder => CreateForFolder(folder.Key, [.. folder], temporarySuffix))
            .ToList();

    // When a new name still belongs to another item, as in a swap, the item waits with a temporary one.
    private static IEnumerable<RenameStep> CreateForFolder(string folder, IReadOnlyList<PlannedRename> renames, string temporarySuffix)
    {
        var current = renames.Select(rename => rename.Item.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var waiting = renames.Where(rename => !IsSame(rename.NewName, rename.Item.Name) && current.Contains(rename.NewName)).ToList();
        return
        [
            .. waiting.Select(rename => new RenameStep(rename.Item.Name, rename.Item.FullPath, GetTemporaryPath(rename))),
            .. renames.Except(waiting).Select(rename => new RenameStep(rename.Item.Name, rename.Item.FullPath, GetPath(rename.NewName))),
            .. waiting.Select(rename => new RenameStep(rename.Item.Name, GetTemporaryPath(rename), GetPath(rename.NewName)))
        ];

        string GetTemporaryPath(PlannedRename rename) => GetPath(rename.Item.Name + temporarySuffix);

        string GetPath(string name) => LocationPath.Combine(folder, name);
    }

    private static bool IsSame(string first, string second) => first.Equals(second, StringComparison.OrdinalIgnoreCase);
}
