using AuraDock.Domain.Files.Archives;

namespace AuraDock.Tests.Files.Archives;

public sealed class ArchivedPathTests
{
    [Theory]
    [InlineData("docs/note.txt", @"docs\note.txt")]
    [InlineData("./docs//note.txt", @"docs\note.txt")]
    [InlineData("/etc/passwd", @"etc\passwd")]
    [InlineData(@"C:\Windows\a.dll", @"C_\Windows\a.dll")]
    [InlineData(@"\\server\share\a", @"server\share\a")]
    [InlineData("a.txt:hidden", "a.txt_hidden")]
    [InlineData("end. ", "end")]
    [InlineData(".. /a", @"_\a")]
    [InlineData("nul.txt", "_nul.txt")]
    [InlineData("COM1", "_COM1")]
    [InlineData("console", "console")]
    [InlineData("日本 é 😀.txt", "日本 é 😀.txt")]
    [InlineData("./", "")]
    public void StaysInsideTheFolderWithANameOfWindows(string name, string path) => Assert.Equal(path, ArchivedPath.Clean(name));

    [Theory]
    [InlineData("../a")]
    [InlineData(@"docs\..\..\a")]
    [InlineData("docs/..")]
    public void RefusesToLeaveTheFolder(string name) => Assert.Null(ArchivedPath.Clean(name));
}
