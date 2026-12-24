using AuraDock.Domain.Files.Tags;
using AuraDock.UseCases.Files.Tags;

namespace AuraDock.Tests.Files.Tags;

internal sealed class TagRepositoryStub : ITagRepository
{
    public Dictionary<string, IReadOnlyList<TagColor>> Saved { get; private set; } = [];

    public IReadOnlyDictionary<string, IReadOnlyList<TagColor>> Load() => Saved;

    public void Save(IReadOnlyDictionary<string, IReadOnlyList<TagColor>> tags) => Saved = new(tags);
}
