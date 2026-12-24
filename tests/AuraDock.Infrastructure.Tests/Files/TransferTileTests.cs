using AuraDock.Infrastructure.Files.Progress;

namespace AuraDock.Infrastructure.Tests.Files;

public sealed class TransferTileTests
{
    [Fact]
    public void ReadsWhatWindowsShows()
    {
        var transfer = CreateTile("13% complete").Describe(false);

        Assert.Equal("Copying 8 items from Photos to Backup", transfer.Description);
        Assert.Equal("beach.jpg", transfer.ItemName);
        Assert.Equal("7 (12 MB)", transfer.ItemsLeft);
        Assert.Equal(0.13, transfer.Fraction);
    }

    [Theory]
    [InlineData("Pausado - 22% concluído", 0.22)]
    [InlineData("%45 tamamlandı", 0.45)]
    [InlineData("100 % terminé", 1.0)]
    public void ReadsThePercentageInAnyLanguage(string summary, double expected) =>
        Assert.Equal(expected, CreateTile(summary).Describe(false).Fraction);

    [Fact]
    public void WithoutAPercentageItIsStillCounting() => Assert.Null(CreateTile("Calculating...").Describe(false).Fraction);

    // An invisible question would leave the transfer waiting forever.
    [Fact]
    public void AQuestionIsNotOnlyProgress()
    {
        var question = new TransferTile("1", [("eltStartText", "Copying 1 item"), ("eltConflictInterruptDescription", "The destination already has this file"), ("IdTileKeepSource", "Replace")]);

        Assert.False(question.IsOnlyProgress);
        Assert.True(CreateTile("13% complete").IsOnlyProgress);
    }

    private static TransferTile CreateTile(string summary) => new("1",
    [
        ("eltStartText", "Copying 8 items from "),
        ("eltFirstLocation", "Photos"),
        ("eltMiddleText", " to "),
        ("eltSecondLocation", "Backup"),
        ("eltPauseButton", "Pause the operation"),
        ("eltCancelButton", "Cancel"),
        ("eltSummary", summary),
        ("eltItemName", "beach.jpg"),
        ("eltItemsRemaining", "7 (12 MB)")
    ]);
}
