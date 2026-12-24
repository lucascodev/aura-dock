using System.Text;

namespace AuraDock.UseCases.Terminal.Emulation;

// Splits what the shell sends into text and commands. A command can arrive cut in the middle, so the state is kept between calls.
public sealed class ControlParser(IControlHandler handler)
{
    private const char Escape = '\x1b';
    private const char Bell = '\a';
    private const char Cancel = '\x18';
    private const char Substitute = '\x1a';
    private const int MaximumText = 65536;
    private const int MaximumParameters = 32;
    private const int MaximumValue = 1_000_000;

    private readonly StringBuilder text = new();
    private readonly List<int> parameters = [];
    private State state;
    private char prefix;
    private char intermediate;
    private char highSurrogate;

    private enum State { Ground, Escape, Sequence, SystemCommand, SystemCommandEscape, Ignored, IgnoredEscape }

    public void Parse(ReadOnlySpan<char> input)
    {
        foreach (var character in input) Accept(character);
    }

    private void Accept(char character)
    {
        if (character is Cancel or Substitute)
        {
            state = State.Ground;
            return;
        }
        switch (state)
        {
            case State.Ground: AcceptText(character); break;
            case State.Escape: AcceptEscape(character); break;
            case State.Sequence: AcceptSequence(character); break;
            case State.SystemCommand: AcceptSystemCommand(character); break;
            case State.SystemCommandEscape:
                handler.SystemCommand(text.ToString());
                Leave(character);
                break;
            case State.Ignored:
                if (character == Escape) state = State.IgnoredEscape;
                else if (character == Bell) state = State.Ground;
                break;
            case State.IgnoredEscape: Leave(character); break;
        }
    }

    // Strings end with ESC \, and any other character after ESC begins a new command.
    private void Leave(char character)
    {
        state = State.Ground;
        if (character == '\\') return;
        BeginEscape();
        AcceptEscape(character);
    }

    private void AcceptText(char character)
    {
        if (character == Escape)
        {
            BeginEscape();
        }
        else if (character < ' ')
        {
            handler.Control(character);
        }
        else if (char.IsHighSurrogate(character))
        {
            highSurrogate = character;
        }
        else if (char.IsLowSurrogate(character))
        {
            if (highSurrogate != 0) handler.Print(char.ConvertToUtf32(highSurrogate, character));
            highSurrogate = '\0';
        }
        else if (character is not '\x7f' and not (>= '\x80' and < '\xa0'))
        {
            handler.Print(character);
        }
    }

    private void BeginEscape()
    {
        state = State.Escape;
        prefix = '\0';
        intermediate = '\0';
        parameters.Clear();
        text.Clear();
    }

    private void AcceptEscape(char character)
    {
        switch (character)
        {
            case Escape: BeginEscape(); return;
            case '[': state = State.Sequence; return;
            case ']': state = State.SystemCommand; return;
            case 'P' or 'X' or '^' or '_': state = State.Ignored; return;
            case < ' ': handler.Control(character); return;
            case <= '/': intermediate = character; return;
        }
        state = State.Ground;
        handler.Escape(intermediate, character);
    }

    private void AcceptSequence(char character)
    {
        switch (character)
        {
            case Escape: BeginEscape(); return;
            case < ' ': handler.Control(character); return;
            case >= '0' and <= '9':
                if (parameters.Count == 0) parameters.Add(0);
                parameters[^1] = Math.Min(MaximumValue, (parameters[^1] * 10) + character - '0');
                return;
            case ';' or ':':
                if (parameters.Count == 0) parameters.Add(0);
                if (parameters.Count < MaximumParameters) parameters.Add(0);
                return;
            case >= '<' and <= '?': prefix = character; return;
            case <= '/': intermediate = character; return;
        }
        state = State.Ground;
        if (character != '\x7f') handler.Sequence(new ControlSequence(prefix, intermediate, character, [.. parameters]));
    }

    private void AcceptSystemCommand(char character)
    {
        if (character == Bell)
        {
            state = State.Ground;
            handler.SystemCommand(text.ToString());
        }
        else if (character == Escape)
        {
            state = State.SystemCommandEscape;
        }
        else if (text.Length < MaximumText)
        {
            text.Append(character);
        }
    }
}
