using AuraDock.Domain.Files;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Files.Tags;
using AuraDock.Infrastructure.Files.Browsing;
using AuraDock.UseCases.Files.Tags;

namespace AuraDock.Infrastructure.Files.Tags;

public sealed class TaggedItems(FileTags tags)
{
    // Only the tags in use, so that the sidebar does not grow for who does not want them.
    public IReadOnlyList<Place> GetPlaces() =>
        Enum.GetValues<TagColor>().Where(tag => FindPaths(tag).Any()).Select(tag => new Place(TagLocation.GetName(tag), TagLocation.GetPath(tag), PlaceKind.Tag)).ToList();

    // A file may be in a drive that is not connected now, so what is missing keeps its tag.
    public IReadOnlyList<FileItem> GetItems(TagColor tag) =>
        FindPaths(tag).Select(LocalItem.Find).OfType<FileItem>().ToList();

    // In the trash they keep the tag, to have it when they come back, but are not among the others.
    private IEnumerable<string> FindPaths(TagColor tag) => tags.FindPaths(tag).Where(path => !TrashPath.IsInTrash(path));
}
