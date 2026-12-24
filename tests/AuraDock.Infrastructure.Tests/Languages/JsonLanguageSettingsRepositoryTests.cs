using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Languages;
using AuraDock.Infrastructure.Tests.Common;
using AuraDock.UseCases.Languages;

namespace AuraDock.Infrastructure.Tests.Languages;

public sealed class JsonLanguageSettingsRepositoryTests : IDisposable
{
    private readonly TemporaryFolder files = new();
    private readonly JsonLanguageSettingsRepository repository;

    public JsonLanguageSettingsRepositoryTests()
    {
        files.CreateFolder("config");
        repository = new JsonLanguageSettingsRepository(new ConfigurationFolder(files.CreateFolder("app")));
    }

    [Fact]
    public void FollowsWindowsUntilSomeoneChooses() => Assert.Equal("", repository.Load().Code);

    [Fact]
    public void RemembersTheChoice()
    {
        repository.Save(new LanguageSettings { Code = "en" });

        Assert.Equal("en", repository.Load().Code);
    }

    public void Dispose() => files.Dispose();
}
