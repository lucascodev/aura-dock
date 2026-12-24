using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Files.Tags;

namespace AuraDock.Tests.Files.Tags;

public sealed class TagLocationTests
{
    [Fact]
    public void EveryTagIsFoundByItsPlace()
    {
        foreach (var tag in Enum.GetValues<TagColor>())
        {
            var path = TagLocation.GetPath(tag);
            Assert.Equal<TagColor?>(tag, TagLocation.Find(path));
            Assert.Equal(TagLocation.GetName(tag), LocationPath.GetName(path));
        }
    }

    [Fact]
    public void AFolderIsNotATag() => Assert.Null(TagLocation.Find(@"C:\red"));

    [Fact]
    public void ATagHasNoParentAndTakesNoFiles()
    {
        var path = TagLocation.GetPath(TagColor.Red);

        Assert.Null(LocationPath.GetParent(path));
        Assert.False(LocationPath.AcceptsFiles(path));
        Assert.Equal(path, Assert.Single(LocationPath.GetTrail(path)));
    }
}
