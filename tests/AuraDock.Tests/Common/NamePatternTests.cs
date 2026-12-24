using AuraDock.UseCases.Common.Text;

namespace AuraDock.Tests.Common;

public sealed class NamePatternTests
{
    [Theory]
    [InlineData("*.jpg", "beach.JPG", true)]
    [InlineData("*.jpg", "beach.jpeg", false)]
    [InlineData("trip?.png", "Trip1.png", true)]
    [InlineData("trip?.png", "Trip10.png", false)]
    [InlineData("*.jpg; *.png", "map.png", true)]
    [InlineData("*.jpg;", "map.png", false)]
    [InlineData("report", "Yearly report.docx", true)]
    [InlineData("ferias*", "Férias 2026", true)]
    [InlineData("*ção.txt", "Relacao.txt", true)]
    [InlineData("a[1].txt", "a[1].txt", true)]
    [InlineData("", "map.png", false)]
    [InlineData(" ; ", "map.png", false)]
    [InlineData("\\", "map.png", false)]
    public void FindsNames(string pattern, string name, bool isFound) => Assert.Equal(isFound, new NamePattern(pattern).Matches(name));
}
