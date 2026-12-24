using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Files.Tags;
using AuraDock.UseCases.Files.Transfer;

namespace AuraDock.UseCases.Files.Tags;

// The color tags of the files. They stay in a list of the app, because writing in the files would change their dates.
public sealed class FileTags
{
    private readonly Lock access = new();
    private readonly ITagRepository repository;
    private readonly Dictionary<string, IReadOnlyList<TagColor>> tags;

    public FileTags(ITagRepository repository)
    {
        this.repository = repository;
        tags = new Dictionary<string, IReadOnlyList<TagColor>>(StringComparer.OrdinalIgnoreCase);
        foreach (var (path, colors) in repository.Load()) tags[path] = colors;
    }

    // Copying and moving end in another thread, and this comes from it.
    public event Action? Changed;

    public IReadOnlyList<TagColor> Get(string path)
    {
        lock (access) return tags.GetValueOrDefault(path, []);
    }

    public IReadOnlyList<string> FindPaths(TagColor tag)
    {
        lock (access) return tags.Where(entry => entry.Value.Contains(tag)).Select(entry => entry.Key).ToList();
    }

    // With several items, the tag only leaves when all of them have it.
    public void Toggle(IReadOnlyList<string> paths, TagColor tag) => Change(() =>
    {
        var isRemoving = paths.All(path => tags.GetValueOrDefault(path, []).Contains(tag));
        foreach (var path in paths)
        {
            var others = tags.GetValueOrDefault(path, []).Where(color => color != tag);
            Set(path, isRemoving ? others : others.Append(tag));
        }
        return paths.Count > 0;
    });

    public void Move(IReadOnlyList<TransferredItem> items) => Change(() => Follow(items, true));

    public void Copy(IReadOnlyList<TransferredItem> items) => Change(() => Follow(items, false));

    public void Forget(Func<string, bool> isLost) => Change(() =>
    {
        var lost = tags.Keys.Where(isLost).ToList();
        foreach (var path in lost) tags.Remove(path);
        return lost.Count > 0;
    });

    // What is inside a folder goes along with it.
    private bool Follow(IReadOnlyList<TransferredItem> items, bool isMoving)
    {
        var hasChanged = false;
        foreach (var item in items)
        {
            var followed = tags.Where(entry => LocationPath.IsInside(entry.Key, item.From)).ToList();
            // First the old ones leave, because only the case of the name may be changing.
            if (isMoving) foreach (var (path, _) in followed) tags.Remove(path);
            foreach (var (path, colors) in followed) tags[item.To + path[item.From.Length..]] = colors;
            hasChanged |= followed.Count > 0;
        }
        return hasChanged;
    }

    private void Set(string path, IEnumerable<TagColor> colors)
    {
        var sorted = colors.Order().ToList();
        if (sorted.Count > 0) tags[path] = sorted;
        else tags.Remove(path);
    }

    private void Change(Func<bool> change)
    {
        lock (access)
        {
            if (!change()) return;
            repository.Save(tags);
        }
        Changed?.Invoke();
    }
}
