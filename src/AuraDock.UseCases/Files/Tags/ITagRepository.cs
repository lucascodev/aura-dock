using AuraDock.Domain.Files.Tags;

namespace AuraDock.UseCases.Files.Tags;

public interface ITagRepository
{
    IReadOnlyDictionary<string, IReadOnlyList<TagColor>> Load();
    void Save(IReadOnlyDictionary<string, IReadOnlyList<TagColor>> tags);
}
