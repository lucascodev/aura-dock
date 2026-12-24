namespace AuraDock.Domain.Terminal.Screen;

// Choices that the running app makes about keyboard, mouse and cursor.
public sealed class TerminalModes
{
    public bool UsesApplicationCursorKeys { get; set; }
    public bool UsesBracketedPaste { get; set; }
    public bool ReportsFocus { get; set; }
    public bool IsCursorVisible { get; set; } = true;
    public bool WrapsLines { get; set; } = true;
    public bool InsertsCharacters { get; set; }
    public bool IsOriginRelative { get; set; }
    public MouseReporting Mouse { get; set; }
    public bool UsesSgrMouse { get; set; }
    public CursorShape? CursorShape { get; set; }
}
