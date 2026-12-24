using AuraDock.Domain.Files;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Files.Renaming;

namespace AuraDock.UseCases.Files.Renaming;

public sealed class RenameFiles(IFileRenamer renamer)
{
    private const int Capacity = 20;
    private const int TemporaryLength = 8;
    private readonly LinkedList<IReadOnlyList<RenameStep>> history = new();
    // Holding Ctrl+Z asks for the next one before the first has finished.
    private readonly Lock turn = new();

    public bool CanUndo => history.Count > 0;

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

    public void Undo()
    {
        lock (turn)
        {
            if (history.Last is not { } last) return;
            try
            {
                renamer.Run(last.Value.Reverse().Select(step => step.Reverse()).ToList());
            }
            catch (FileNotFoundException)
            {
                // It will never work again, and would stay in front of the older ones.
                history.Remove(last);
                throw;
            }
            history.Remove(last);
        }
    }

    private void Run(IReadOnlyList<RenameStep> steps)
    {
        lock (turn)
        {
            renamer.Run(steps);
            history.AddLast(steps);
            if (history.Count > Capacity) history.RemoveFirst();
        }
    }
}
