using System.Runtime.CompilerServices;
using AuraDock.Desktop.Features.Terminal.Painting;
using AuraDock.Domain.Terminal.Cells;
using AuraDock.UseCases.Terminal.Commands;
using AuraDock.UseCases.Terminal.Plugins;
using AuraDock.UseCases.Terminal.Sessions;

namespace AuraDock.Desktop.Features.Terminal.Assistance;

// The plugins that act on the command being typed: its colors and the suggestion after it.
internal sealed class InputAssistant(TerminalSession session, TerminalServices services)
{
    private readonly ConditionalWeakTable<TerminalLine, RowHighlights> highlights = [];
    private string text = "";

    public CommandInput? Input { get; private set; }
    public string Suggestion { get; private set; } = "";

    public void Update()
    {
        Input = session.Tracker.ReadInput();
        text = Input?.Text ?? "";
        Suggestion = FindSuggestion();
        if (Input is not null && services.Preferences.Settings.IsEnabled(TerminalPlugin.Syntax)) UpdateColors(Input);
    }

    public RowHighlights? GetHighlights(TerminalLine line) =>
        services.Preferences.Settings.IsEnabled(TerminalPlugin.Syntax) && highlights.TryGetValue(line, out var known) && known.Version == line.Version ? known : null;

    public string TakeWord()
    {
        var end = 0;
        while (end < Suggestion.Length && Suggestion[end] is ' ' or '/' or '\\') end++;
        while (end < Suggestion.Length && Suggestion[end] is not (' ' or '/' or '\\')) end++;
        return Suggestion[..end];
    }

    private string FindSuggestion()
    {
        if (Input is not { IsCursorAtEnd: true } || !services.Preferences.Settings.IsEnabled(TerminalPlugin.Suggestions)) return "";
        return services.History.Complete(text, session.Tracker.Folder) is { } full ? full[text.Length..] : "";
    }

    private void UpdateColors(CommandInput input)
    {
        var rows = new Dictionary<TerminalLine, RowHighlights>();
        foreach (var highlight in services.Highlighter.Highlight(input.Text, session.Profile))
        {
            foreach (var (line, column) in input.Places.Skip(highlight.Start).Take(highlight.Length))
            {
                if (!rows.TryGetValue(line, out var row)) rows[line] = row = new RowHighlights(line.Width, line.Version);
                row[column] = highlight.Kind;
            }
        }
        foreach (var line in input.Places.Select(place => place.Line).Distinct())
        {
            highlights.Remove(line);
            if (rows.TryGetValue(line, out var row)) highlights.Add(line, row);
        }
    }
}
