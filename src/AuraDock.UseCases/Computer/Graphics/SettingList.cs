namespace AuraDock.UseCases.Computer.Graphics;

// Windows keeps some options together in one text, such as "First=1;Second=0;".
public static class SettingList
{
    public static string? Get(string text, string name) => Split(text).Where(pair => pair.Name == name).Select(pair => pair.Value).FirstOrDefault();

    public static string Set(string text, string name, string value)
    {
        var pairs = Split(text).Where(pair => pair.Name != name).Append((Name: name, Value: value));
        return string.Concat(pairs.Select(pair => $"{pair.Name}={pair.Value};"));
    }

    private static IEnumerable<(string Name, string Value)> Split(string text) => text
        .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Select(part => part.Split('=', 2))
        .Where(parts => parts.Length == 2)
        .Select(parts => (parts[0], parts[1]));
}
