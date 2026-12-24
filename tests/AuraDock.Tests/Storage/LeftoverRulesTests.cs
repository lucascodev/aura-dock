using AuraDock.UseCases.Storage.Cleaning;

namespace AuraDock.Tests.Storage;

public sealed class LeftoverRulesTests
{
    [Theory]
    [InlineData("node_modules", "package.json")]
    [InlineData("bin", "App.csproj")]
    [InlineData(".godot", "project.godot")]
    public void AFolderThatCanBeMadeAgainIsALeftover(string folder, string neighbor) => Assert.True(LeftoverRules.IsLeftover(folder, [neighbor]));

    [Theory]
    [InlineData("node_modules", "readme.md")]
    [InlineData("bin", "run.sh")]
    [InlineData("src", "package.json")]
    [InlineData("Library", "books")]
    public void WithoutTheFileThatMakesItAgainItIsKept(string folder, string neighbor) => Assert.False(LeftoverRules.IsLeftover(folder, [neighbor]));
}
