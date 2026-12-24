using AuraDock.Domain.Files.Renaming;
using AuraDock.UseCases.Files.Renaming;
using AuraDock.UseCases.Files.Tags;
using AuraDock.UseCases.Files.Transfer;

namespace AuraDock.Infrastructure.Files.Tags;

public sealed class TaggedRenamer(IFileRenamer renamer, FileTags tags) : IFileRenamer
{
    public IReadOnlySet<string> GetNames(string folder) => renamer.GetNames(folder);

    public void Run(IReadOnlyList<RenameStep> steps)
    {
        renamer.Run(steps);
        tags.Move(steps.Select(step => new TransferredItem(step.From, step.To)).ToList());
    }
}
