using AuraDock.Domain.Files;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Files.Renaming;
using AuraDock.UseCases.Files.Changes;

namespace AuraDock.UseCases.Files.Renaming;

public sealed class RenameFiles(IFileRenamer renamer, FileHistory history)
{
    private const int TemporaryLength = 8;

    public IReadOnlyDictionary<string, IReadOnlySet<string>> ReadNames(IReadOnlyList<FileItem> items) =>
        items.Select(RenamePlan.GetFolder).Distinct().ToDictionary(folder => folder, renamer.GetNames);

    public void Rename(FileItem item, string name)
    {
        var newName = FileName.Clean(name);
        if (!FileName.IsValid(newName)) throw new IOException(T("The name cannot be empty or contain \\ / : * ? \" < > |"));
        if (newName == item.Name) return;
        Run([new RenameStep(item.Name, item.FullPath, LocationPath.Combine(RenamePlan.GetFolder(item), newName))]);
    }

    public void Rename(IReadOnlyList<PlannedRename> plan)
    {
        if (plan.Any(rename => rename.Problem != RenameProblem.None)) throw new ArgumentException("The plan has a problem.", nameof(plan));
        var steps = RenameSteps.Create(plan, $".{Guid.NewGuid().ToString("N")[..TemporaryLength]}");
        if (steps.Count > 0) Run(steps);
    }

    private void Run(IReadOnlyList<RenameStep> steps)
    {
        renamer.Run(steps);
        history.Add(new RenamedItems(steps, renamer));
    }
}
