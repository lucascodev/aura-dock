using AuraDock.Domain.Terminal.Cells;

namespace AuraDock.UseCases.Terminal.Commands;

// Where a command was typed. Clearing the screen reuses the same lines for other text, so what they said is remembered too.
public sealed class CommandPlace(TerminalLine promptLine, TerminalLine inputLine)
{
    private readonly string prompt = Read(promptLine);
    private readonly string input = Read(inputLine);

    public TerminalLine Line => promptLine;

    public bool IsStillThere => Matches(inputLine, input) && Matches(promptLine, prompt);

    // A narrower window cuts the end of the line, which does not mean that the command left.
    private static bool Matches(TerminalLine line, string text) => Read(line) == (text.Length > line.Width ? text[..line.Width].TrimEnd() : text);

    private static string Read(TerminalLine line) => line.GetText().TrimEnd();
}
