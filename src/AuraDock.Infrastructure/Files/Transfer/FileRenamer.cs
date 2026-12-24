using AuraDock.Domain.Files.Renaming;
using AuraDock.UseCases.Files.Renaming;

namespace AuraDock.Infrastructure.Files.Transfer;

public sealed class FileRenamer : IFileRenamer
{
    public IReadOnlySet<string> GetNames(string folder) =>
        Directory.EnumerateFileSystemEntries(folder).Select(path => Path.GetFileName(path)).ToHashSet(StringComparer.OrdinalIgnoreCase);

    public void Run(IReadOnlyList<RenameStep> steps)
    {
        var done = new Stack<RenameStep>();
        foreach (var step in steps)
        {
            try
            {
                Move(step);
                done.Push(step);
            }
            catch (Exception exception) when (IsExpected(exception))
            {
                throw CreateFailure(step, exception, TryPutBack(done));
            }
        }
    }

    private static void Move(RenameStep step)
    {
        if (!Path.Exists(step.From)) throw new FileNotFoundException(T("The item is no longer there."));
        var changesOnlyCase = step.To.Equals(step.From, StringComparison.OrdinalIgnoreCase);
        if (!changesOnlyCase && Path.Exists(step.To)) throw new IOException(T("There is already an item with this name in this folder."));
        if (Directory.Exists(step.From)) Directory.Move(step.From, step.To);
        else File.Move(step.From, step.To);
    }

    private static bool TryPutBack(Stack<RenameStep> done)
    {
        var isComplete = true;
        foreach (var step in done)
        {
            try
            {
                Move(step.Reverse());
            }
            catch (Exception exception) when (IsExpected(exception))
            {
                isComplete = false;
            }
        }
        return isComplete;
    }

    private static IOException CreateFailure(RenameStep step, Exception cause, bool isPutBack)
    {
        var message = isPutBack
            ? T($"\"{step.Name}\" could not be renamed, so nothing was changed.\n\n{cause.Message}")
            : T($"\"{step.Name}\" could not be renamed, and some of the others could not go back to their names.\n\n{cause.Message}");
        return cause is FileNotFoundException ? new FileNotFoundException(message, cause) : new IOException(message, cause);
    }

    private static bool IsExpected(Exception exception) => exception is IOException or UnauthorizedAccessException;
}
