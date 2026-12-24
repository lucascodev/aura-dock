using AuraDock.UseCases.Launcher;

namespace AuraDock.Tests.Launcher;

public sealed class InstalledAppSearchTests
{
    private static readonly InstalledApp[] Apps = new[] { "Acesso de voz", "Blender 5.2", "Claude", "Configurações", "DBeaver", "Discord", "Microsoft Edge" }
        .Select(name => new InstalledApp(name, name))
        .ToArray();

    [Theory]
    [InlineData("d", "DBeaver, Discord, Acesso de voz")]
    [InlineData("configuracoes", "Configurações")]
    [InlineData("edge", "Microsoft Edge")]
    [InlineData("zzz", "")]
    public void FindsByBeginningWordAndWithoutAccents(string query, string expected) =>
        Assert.Equal(expected, string.Join(", ", InstalledAppSearch.Find(Apps, query).Select(app => app.Name)));

    [Fact]
    public void WithoutATextShowsEverything() => Assert.Equal(Apps.Length, InstalledAppSearch.Find(Apps, " ").Count);
}
