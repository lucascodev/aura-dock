using AuraDock.UseCases.Files.Locations;

namespace AuraDock.Tests.Files;

public sealed class FolderRelocationTests
{
    [Theory]
    [InlineData(@"D:\Downloads")]
    [InlineData(@"C:\Users\me\Downloads2")]
    public void AcceptsAFolderOfItsOwn(string target) => Assert.Null(FindProblem(target));

    [Theory]
    [InlineData(@"D:\")]
    [InlineData(@"C:\Users\me\downloads\")]
    [InlineData(@"C:\Users\me\Downloads\inside")]
    [InlineData(@"C:\Users\me")]
    [InlineData(@"C:\Users")]
    [InlineData(@"C:\Users\me\Documents")]
    public void RefusesFoldersThatWouldMixFiles(string target) => Assert.NotNull(FindProblem(target));

    private static string? FindProblem(string target) => FolderRelocation.FindProblem(@"C:\Users\me\Downloads", target, @"C:\Users\me", [@"C:\Users\me\Documents"]);
}
