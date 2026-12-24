namespace AuraDock.UseCases.Files.Browsing;

public sealed record FileGroup(int Order, string Name)
{
    public static FileGroup None { get; } = new(0, "");
}
