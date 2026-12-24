using AuraDock.Domain.Files.Tags;
using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Common.Json;
using AuraDock.UseCases.Files.Tags;

namespace AuraDock.Infrastructure.Files.Tags;

public sealed class JsonTagRepository(ConfigurationFolder folder) : ITagRepository
{
    private readonly JsonStore store = new(folder, folder.TagsFile) { KeepsCopy = true };

    public IReadOnlyDictionary<string, IReadOnlyList<TagColor>> Load() => store.Read<Dictionary<string, IReadOnlyList<TagColor>>>() ?? [];

    public void Save(IReadOnlyDictionary<string, IReadOnlyList<TagColor>> tags) => store.Write(tags);
}
