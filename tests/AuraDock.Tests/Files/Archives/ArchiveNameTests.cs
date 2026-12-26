using AuraDock.Domain.Files.Archives;

namespace AuraDock.Tests.Files.Archives;

public sealed class ArchiveNameTests
{
    [Theory]
    [InlineData("trip.zip", "trip")]
    [InlineData("trip.7Z", "trip")]
    [InlineData("site.tar.gz", "site")]
    [InlineData("site.v2.tgz", "site.v2")]
    [InlineData("trip.part01.rar", "trip")]
    [InlineData("trip.party.rar", "trip.party")]
    public void TheFolderHasTheNameWithoutTheExtension(string name, string folder) => Assert.Equal(folder, ArchiveName.GetFolderName(name));

    [Theory]
    [InlineData("a.rar", true)]
    [InlineData("a.tar.XZ", true)]
    [InlineData("a.zip", false)]
    [InlineData("a.gz", false)]
    [InlineData("a.txt", false)]
    [InlineData(".rar", false)]
    public void KnowsTheFormatsOfTheLibrary(string name, bool isOther) => Assert.Equal(isOther, ArchiveName.IsOther(name));

    [Theory]
    [InlineData("trip.part1.rar", 1)]
    [InlineData("trip.PART012.rar", 12)]
    [InlineData("trip.rar", null)]
    [InlineData("trip.part1.7z", null)]
    public void ReadsTheNumberOfThePart(string name, int? part) => Assert.Equal(part, ArchiveName.GetPart(name));
}
