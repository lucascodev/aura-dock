namespace AuraDock.UseCases.Wallpapers;

public sealed record Wallpaper(string Path, string Name, string Collection)
{
    public const string OwnCollection = "Minhas imagens";

    public bool IsOwn => Collection == OwnCollection;

    // Files of the collections are named "Collection - Name".
    public static Wallpaper FromFile(string path)
    {
        var name = System.IO.Path.GetFileNameWithoutExtension(path);
        var parts = name.Split(" - ", 2);
        return parts.Length == 2 ? new Wallpaper(path, parts[1], parts[0]) : new Wallpaper(path, name, "Outros");
    }
}
