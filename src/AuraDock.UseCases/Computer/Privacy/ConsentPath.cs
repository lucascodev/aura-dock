namespace AuraDock.UseCases.Computer.Privacy;

// Windows writes the path of a desktop program with # in place of each separator.
public static class ConsentPath
{
    public static string Decode(string key) => key.Replace('#', '\\');

    public static string GetFamily(string target)
    {
        var id = target[(target.LastIndexOf('\\') + 1)..];
        var end = id.IndexOf('!');
        return end < 0 ? "" : id[..end];
    }
}
