using AuraDock.Domain.Windowing.Headers;

namespace AuraDock.Tests.Windowing;

public sealed class CaptionButtonScanTests
{
    [Theory]
    [InlineData(138, 53)]
    [InlineData(138, 40)]
    [InlineData(137, 33)]
    public void MeasuresTheButtonsAndRecognizesThemAgain(int width, int height)
    {
        var app = new FakeCaptionButtons(width, height);
        var buttons = app.CreateScan().Measure();
        Assert.Equal(new CaptionButtons(width, height), buttons);
        Assert.True(app.CreateScan().Matches(buttons!));
    }

    [Theory]
    [InlineData(138, 15)]
    [InlineData(165, 53)]
    [InlineData(100, 53)]
    [InlineData(138, 70)]
    public void NoticesAWrongSize(int width, int height) =>
        Assert.False(new FakeCaptionButtons(138, 53).CreateScan().Matches(new CaptionButtons(width, height)));

    [Fact]
    public void TellsWhenTheAppDoesNotAnswer()
    {
        var scan = new FakeCaptionButtons(138, 53) { Answers = false }.CreateScan();
        Assert.Null(scan.Measure());
        Assert.False(scan.IsComplete);
    }
}
