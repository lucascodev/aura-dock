namespace AuraDock.UseCases.Terminal.Plugins;

public static class PasteText
{
    private const string Start = "\x1b[200~";
    private const string End = "\x1b[201~";

    // A break only at the end does not count, but it is removed so nothing runs by itself.
    // Invisible keys, such as the one that ends the marks, could turn the rest of the text into commands.
    public static string Clean(string text) => string.Concat(text.Replace("\r\n", "\n").Replace('\r', '\n').TrimEnd('\n').Where(character => character is '\n' or '\t' || !char.IsControl(character)));

    public static bool HasManyLines(string text) => text.Contains('\n');

    // Apps that understand the marks receive everything as text instead of running each line.
    public static string Encode(string text, bool usesMarks)
    {
        var lines = text.Replace('\n', '\r');
        return usesMarks ? Start + lines + End : lines;
    }
}
