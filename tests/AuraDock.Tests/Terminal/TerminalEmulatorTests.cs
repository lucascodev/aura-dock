using AuraDock.UseCases.Terminal.Emulation;

namespace AuraDock.Tests.Terminal;

public sealed class TerminalEmulatorTests
{
    private readonly TerminalEmulator emulator = new(20, 5);

    [Fact]
    public void WritesTextOverWhatWasErased()
    {
        emulator.Write("old text\r\u001b[Knew");

        Assert.Equal("new", ReadLine(0));
    }

    [Fact]
    public void UnderstandsACommandCutInTheMiddle()
    {
        emulator.Write("\u001b[3");
        emulator.Write(";5Hx");

        Assert.Equal("    x", ReadLine(2));
    }

    [Fact]
    public void GivesTheScreenBackAfterAFullScreenApp()
    {
        emulator.Write("before\u001b[?1049heditor");
        Assert.True(emulator.IsAlternate);

        emulator.Write("\u001b[?1049l");

        Assert.False(emulator.IsAlternate);
        Assert.Equal("before", ReadLine(0));
    }

    [Fact]
    public void AnswersOnlyWithNumbers()
    {
        var answers = new List<string>();
        emulator.Replied += answers.Add;

        emulator.Write("\u001b]0;rm -rf /\a\u001b[21t\u001b[6n");

        Assert.Equal(["\u001b[1;1R"], answers);
    }

    private string ReadLine(int row) => emulator.Screen.GetLine(emulator.Screen.HistoryCount + row).GetText().TrimEnd();
}
