using AuraDock.Domain.Terminal.Cells;
using AuraDock.Domain.Terminal.Screen;
using AuraDock.UseCases.Terminal.Sessions;

namespace AuraDock.UseCases.Terminal.Emulation;

public sealed class TerminalEmulator : IControlHandler
{
    private const int MaximumHistory = 10_000;

    private readonly ControlParser parser;
    private readonly TerminalScreen main;
    private readonly TerminalScreen alternate;
    private bool usesLineDrawing;
    private int lastCharacter;

    public TerminalEmulator(int columns, int rows)
    {
        parser = new ControlParser(this);
        main = new TerminalScreen(columns, rows, MaximumHistory);
        // Full screen apps such as editors use a second screen that keeps no history.
        alternate = new TerminalScreen(columns, rows, 0);
        Screen = main;
    }

    public TerminalScreen Screen { get; private set; }
    public TerminalModes Modes { get; private set; } = new();
    public bool IsAlternate => Screen == alternate;

    // Answers to questions made by the running app.
    public event Action<string>? Replied;
    public event Action<string>? TitleChanged;
    public event Action<string>? FolderChanged;
    public event Action<string>? ShellMarked;
    public event Action? BellRang;

    public void Write(ReadOnlySpan<char> text) => parser.Parse(text);

    public void Resize(int columns, int rows)
    {
        main.Resize(columns, rows);
        alternate.Resize(columns, rows);
    }

    void IControlHandler.Print(int character)
    {
        if (usesLineDrawing) character = LineDrawing.Translate(character);
        var width = CharacterWidth.Get(character);
        if (width == 0) return;
        lastCharacter = character;
        Screen.Write(character, width, Modes);
    }

    void IControlHandler.Control(char character)
    {
        switch (character)
        {
            case '\a': BellRang?.Invoke(); break;
            case '\b': Screen.MoveTo(Screen.CursorRow, Screen.CursorColumn - 1); break;
            case '\t': Screen.Tab(); break;
            case '\n' or '\v' or '\f': Screen.LineFeed(); break;
            case '\r': Screen.CarriageReturn(); break;
            case '\x0e': usesLineDrawing = true; break;
            case '\x0f': usesLineDrawing = false; break;
        }
    }

    void IControlHandler.Escape(char intermediate, char final)
    {
        if (intermediate == '(')
        {
            usesLineDrawing = final == '0';
            return;
        }
        if (intermediate != '\0') return;
        switch (final)
        {
            case '7': Screen.Save(); break;
            case '8': Screen.Restore(); break;
            case 'D': Screen.LineFeed(); break;
            case 'E':
                Screen.CarriageReturn();
                Screen.LineFeed();
                break;
            case 'M': Screen.ReverseLineFeed(); break;
            case 'c': Reset(); break;
        }
    }

    void IControlHandler.Sequence(ControlSequence sequence)
    {
        if (sequence.Prefix == '?')
        {
            if (sequence.Final is 'h' or 'l') SetPrivateModes(sequence.Parameters, sequence.Final == 'h');
            return;
        }
        if (sequence is { Intermediate: ' ', Final: 'q' })
        {
            Modes.CursorShape = ReadCursorShape(sequence.Get(0, 0));
            return;
        }
        if (sequence is { Intermediate: '!', Final: 'p' })
        {
            Modes = new TerminalModes();
            Screen.Style = CellStyle.Default;
            return;
        }
        if (sequence.Prefix == '\0' && sequence.Intermediate == '\0') Execute(sequence);
    }

    void IControlHandler.SystemCommand(string text)
    {
        var separator = text.IndexOf(';');
        if (separator < 0) return;
        var content = text[(separator + 1)..];
        switch (text[..separator])
        {
            case "0" or "2": TitleChanged?.Invoke(content); break;
            case "7": FolderChanged?.Invoke(FolderAddress.Read(content)); break;
            case "9" when content.StartsWith("9;", StringComparison.Ordinal): FolderChanged?.Invoke(content[2..].Trim('"')); break;
            case "133": ShellMarked?.Invoke(content); break;
        }
    }

    private void Execute(ControlSequence sequence)
    {
        var count = sequence.Get(0, 1);
        switch (sequence.Final)
        {
            case 'A': Screen.MoveBy(-count, 0); break;
            case 'B' or 'e': Screen.MoveBy(count, 0); break;
            case 'C' or 'a': Screen.MoveBy(0, count); break;
            case 'D': Screen.MoveBy(0, -count); break;
            case 'E':
                Screen.MoveBy(count, 0);
                Screen.CarriageReturn();
                break;
            case 'F':
                Screen.MoveBy(-count, 0);
                Screen.CarriageReturn();
                break;
            case 'G' or '`': Screen.MoveTo(Screen.CursorRow, count - 1); break;
            case 'd': MoveTo(count - 1, Screen.CursorColumn); break;
            case 'H' or 'f': MoveTo(count - 1, sequence.Get(1, 1) - 1); break;
            case 'I':
                for (var i = 0; i < Math.Min(count, Screen.Columns); i++) Screen.Tab();
                break;
            case 'Z':
                for (var i = 0; i < Math.Min(count, Screen.Columns); i++) Screen.BackTab();
                break;
            case 'J': Screen.EraseInScreen(sequence.Get(0, 0)); break;
            case 'K': Screen.EraseInLine(sequence.Get(0, 0)); break;
            case 'L': Screen.InsertLines(count); break;
            case 'M': Screen.DeleteLines(count); break;
            case '@': Screen.InsertCharacters(count); break;
            case 'P': Screen.DeleteCharacters(count); break;
            case 'X': Screen.EraseCharacters(count); break;
            case 'S': Screen.ScrollUp(count); break;
            case 'T': Screen.ScrollDown(count); break;
            case 'b': Repeat(count); break;
            case 'm': Screen.Style = StyleReader.Apply(Screen.Style, sequence.Parameters); break;
            case 'h' or 'l' when sequence.Get(0, 0) == 4: Modes.InsertsCharacters = sequence.Final == 'h'; break;
            case 'r':
                Screen.SetMargins(sequence.Get(0, 1) - 1, sequence.Get(1, Screen.Rows) - 1);
                MoveTo(0, 0);
                break;
            case 's': Screen.Save(); break;
            case 'u': Screen.Restore(); break;
            case 'c': Replied?.Invoke("\x1b[?61;6;7;22;23;24;28;32;42c"); break;
            case 'n' when sequence.Get(0, 0) == 5: Replied?.Invoke("\x1b[0n"); break;
            case 'n' when sequence.Get(0, 0) == 6: Replied?.Invoke($"\x1b[{Screen.CursorRow + 1};{Screen.CursorColumn + 1}R"); break;
        }
    }

    private void MoveTo(int row, int column) => Screen.MoveTo(Modes.IsOriginRelative ? Math.Min(row + Screen.TopMargin, Screen.BottomMargin) : row, column);

    private void Repeat(int count)
    {
        if (lastCharacter == 0) return;
        for (var i = 0; i < Math.Min(count, Screen.Columns * Screen.Rows); i++) ((IControlHandler)this).Print(lastCharacter);
    }

    private void SetPrivateModes(IReadOnlyList<int> codes, bool isOn)
    {
        foreach (var code in codes)
        {
            switch (code)
            {
                case 1: Modes.UsesApplicationCursorKeys = isOn; break;
                case 6:
                    Modes.IsOriginRelative = isOn;
                    MoveTo(0, 0);
                    break;
                case 7: Modes.WrapsLines = isOn; break;
                case 25: Modes.IsCursorVisible = isOn; break;
                case 47 or 1047: Switch(isOn, false); break;
                case 1048 when isOn: Screen.Save(); break;
                case 1048: Screen.Restore(); break;
                case 1049: Switch(isOn, true); break;
                case 1000: Modes.Mouse = isOn ? MouseReporting.Clicks : MouseReporting.None; break;
                case 1002: Modes.Mouse = isOn ? MouseReporting.Drags : MouseReporting.None; break;
                case 1003: Modes.Mouse = isOn ? MouseReporting.Everything : MouseReporting.None; break;
                case 1004: Modes.ReportsFocus = isOn; break;
                case 1006: Modes.UsesSgrMouse = isOn; break;
                case 2004: Modes.UsesBracketedPaste = isOn; break;
            }
        }
    }

    private void Switch(bool toAlternate, bool savesCursor)
    {
        if (toAlternate == IsAlternate) return;
        if (toAlternate)
        {
            if (savesCursor) main.Save();
            alternate.Style = CellStyle.Default;
            alternate.EraseInScreen(2);
            alternate.MoveTo(main.CursorRow, main.CursorColumn);
            Screen = alternate;
            return;
        }
        Screen = main;
        if (savesCursor) main.Restore();
    }

    private void Reset()
    {
        Screen = main;
        Modes = new TerminalModes();
        usesLineDrawing = false;
        main.Style = CellStyle.Default;
        main.SetMargins(0, main.Rows - 1);
        main.EraseInScreen(2);
        main.MoveTo(0, 0);
    }

    private static CursorShape? ReadCursorShape(int code) => code switch
    {
        1 or 2 => CursorShape.Block,
        3 or 4 => CursorShape.Underline,
        5 or 6 => CursorShape.Bar,
        _ => null
    };
}
