namespace AuraDock.Infrastructure.Tests.Languages;

public sealed class CodeTextReaderTests
{
    [Theory]
    [InlineData("""Text = T("Close");""", "Close")]
    [InlineData("""T("On", "feminine")""", "On|feminine")]
    [InlineData("""T("One\nTwo")""", "One\nTwo")]
    [InlineData("""T($"{count} items")""", "{0} items")]
    [InlineData("""T($"{size:N0} of {(total > 0 ? $"{total}" : "}")}", "disk")""", "{0} of {1}|disk")]
    [InlineData("""T($"{text.Split('\n').Length} lines")""", "{0} lines")]
    public void WritesTheKeyAsTheAppDoes(string code, string expected) => Assert.Equal(expected, CodeTextReader.Read(code).First());

    [Fact]
    public void FindsATextInsideTheValueOfAnother() =>
        Assert.Equal(["{0} now", "On"], CodeTextReader.Read("""T($"{T("On")} now")""").ToList());

    [Fact]
    public void IgnoresOtherMethods() => Assert.Empty(CodeTextReader.Read("""FormatT("Close"); GET("x")"""));
}
