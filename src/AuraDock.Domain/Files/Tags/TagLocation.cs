using AuraDock.Domain.Files.Places;

namespace AuraDock.Domain.Files.Tags;

// Every tag has a place of its own, with the items that have it.
public static class TagLocation
{
    public static string GetPath(TagColor tag) => LocationPath.TagPrefix + tag.ToString().ToLowerInvariant();

    public static TagColor? Find(string path)
    {
        if (!LocationPath.IsTag(path)) return null;
        foreach (var tag in Enum.GetValues<TagColor>())
        {
            if (LocationPath.Same(GetPath(tag), path)) return tag;
        }
        return null;
    }

    public static string GetName(TagColor tag) => tag switch
    {
        TagColor.Red => T("Red"),
        TagColor.Orange => T("Orange"),
        TagColor.Yellow => T("Yellow"),
        TagColor.Green => T("Green"),
        TagColor.Blue => T("Blue"),
        TagColor.Purple => T("Purple"),
        _ => T("Gray")
    };
}
