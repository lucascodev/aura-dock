namespace AuraDock.UseCases.Wallpapers;

public sealed record Wallpaper(string Path, string Name, string Collection)
{
    // Names of a folder and of a saved choice, which stay the same in every language.
    public const string OwnCollection = "Minhas imagens";
    private const string OtherCollection = "Outros";

    public bool IsOwn => Collection == OwnCollection;

    // Files of the collections are named "Collection - Name".
    public static Wallpaper FromFile(string path)
    {
        var name = System.IO.Path.GetFileNameWithoutExtension(path);
        var parts = name.Split(" - ", 2);
        return parts.Length == 2 ? new Wallpaper(path, parts[1], parts[0]) : new Wallpaper(path, name, OtherCollection);
    }

    public static string GetTitle(string collection) => collection switch
    {
        OwnCollection => T("My pictures"),
        OtherCollection => T("Others"),
        _ => collection
    };
}
