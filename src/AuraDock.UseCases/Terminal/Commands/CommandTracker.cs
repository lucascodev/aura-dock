using System.Text;
using AuraDock.Domain.Terminal.Cells;
using AuraDock.UseCases.Terminal.Emulation;

namespace AuraDock.UseCases.Terminal.Commands;

// Follows the marks that the shell sends around the prompt: A starts it, B ends it, C runs the command and D finishes it.
public sealed class CommandTracker(TerminalEmulator emulator, TimeProvider clock)
{
    private const int MaximumRecords = 1000;
    private const int MaximumInputLines = 40;
    // Some prompts write at the far right of the line, which is not part of the command.
    private const string RightPromptGap = "        ";

    private readonly List<CommandRecord> records = [];
    private TerminalLine? promptLine;
    private TerminalLine? inputLine;
    private int inputColumn;
    private string pendingText = "";
    private CommandPlace? pendingPlace;
    private bool tellsStart;

    public IReadOnlyList<CommandRecord> Records => records;
    public CommandRecord? Running => records.Count > 0 && records[^1].IsRunning ? records[^1] : null;
    public bool IsEditing { get; private set; }
    public string Folder { get; set; } = "";

    public event Action<CommandRecord>? Finished;

    public void OnMark(string mark)
    {
        switch (mark.Length > 0 ? mark[0] : '\0')
        {
            case 'A':
                Finish(null);
                promptLine = emulator.Screen.CursorLine;
                break;
            case 'B':
                inputLine = emulator.Screen.CursorLine;
                inputColumn = emulator.Screen.CursorColumn;
                IsEditing = true;
                break;
            case 'C':
                tellsStart = true;
                Start(pendingText);
                break;
            case 'D':
                Finish(mark.Length > 2 && int.TryParse(mark[2..], out var code) ? code : null);
                break;
        }
    }

    // The text is read before the shell moves on, because its output may scroll or clear the screen.
    public void OnEnter()
    {
        if (ReadInput() is not { } input) return;
        pendingText = input.Text.Trim();
        pendingPlace = promptLine is null ? null : new CommandPlace(promptLine, inputLine!);
        if (!tellsStart) Start(pendingText);
    }

    public CommandInput? ReadInput()
    {
        if (!IsEditing || inputLine is null || emulator.IsAlternate) return null;
        var screen = emulator.Screen;
        var first = screen.IndexOf(inputLine);
        var cursorIndex = screen.HistoryCount + screen.CursorRow;
        if (first < 0 || cursorIndex < first || (cursorIndex == first && screen.CursorColumn < inputColumn)) return null;

        var text = new StringBuilder();
        var places = new List<(TerminalLine, int)>();
        var cursor = 0;
        for (var index = first; index < Math.Min(screen.LineCount, first + MaximumInputLines); index++)
        {
            var line = screen.GetLine(index);
            for (var column = index == first ? inputColumn : 0; column < line.Width; column++)
            {
                if (index == cursorIndex && column == screen.CursorColumn) cursor = text.Length;
                if (line[column].IsContinuation) continue;
                foreach (var unit in char.ConvertFromUtf32(line[column].Character))
                {
                    text.Append(unit);
                    places.Add((line, column));
                }
            }
            if (!line.IsWrapped && index >= cursorIndex) break;
        }

        var end = GetEnd(text.ToString(), cursor);
        return new CommandInput(text.ToString(0, end), cursor, places.GetRange(0, end));
    }

    private static int GetEnd(string text, int cursor)
    {
        var rest = text[cursor..];
        var gap = rest.IndexOf(RightPromptGap, StringComparison.Ordinal);
        if (gap >= 0) rest = rest[..gap];
        return cursor + rest.TrimEnd().Length;
    }

    private void Start(string text)
    {
        IsEditing = false;
        pendingText = "";
        if (text.Length == 0 || pendingPlace is not { } place) return;
        pendingPlace = null;
        if (records.Count >= MaximumRecords) records.RemoveRange(0, MaximumRecords / 10);
        records.Add(new CommandRecord(text, place, Folder, clock.GetUtcNow().UtcDateTime));
    }

    private void Finish(int? exitCode)
    {
        if (Running is not { } record) return;
        record.Finish(clock.GetUtcNow().UtcDateTime, exitCode);
        Finished?.Invoke(record);
    }
}
