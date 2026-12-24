using AuraDock.Domain.Files;
using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Files.Browsing;
using AuraDock.Infrastructure.Tests.Common;
using AuraDock.UseCases.Files.Browsing;

namespace AuraDock.Infrastructure.Tests.Files;

public sealed class JsonFolderViewRepositoryTests : IDisposable
{
    private readonly TemporaryFolder files = new();
    private readonly JsonFolderViewRepository repository;

    public JsonFolderViewRepositoryTests()
    {
        files.CreateFolder("config");
        repository = new JsonFolderViewRepository(new ConfigurationFolder(files.CreateFolder("app")));
    }

    [Fact]
    public void StartsWithoutZoom() => Assert.Equal(FolderZoom.Normal, repository.Load().Zoom);

    [Fact]
    public void RemembersTheZoom()
    {
        repository.Save(new FolderViewSettings { Zoom = 1.5 });

        Assert.Equal(1.5, repository.Load().Zoom);
    }

    [Fact]
    public void RemembersThePanels()
    {
        repository.Save(new FolderViewSettings { ShowsInformation = true, InformationWidth = 300, TerminalHeight = 5000 });

        var settings = repository.Load();
        Assert.True(settings.ShowsInformation);
        Assert.Equal(300, settings.InformationWidth);
        Assert.Equal(FolderViewSettings.LargestPanel, settings.TerminalHeight);
    }

    [Fact]
    public void RemembersTheGroups()
    {
        repository.Save(new FolderViewSettings { Grouping = FileGrouping.Modified });

        Assert.Equal(FileGrouping.Modified, repository.Load().Grouping);
    }

    [Fact]
    public void AZoomWrittenByHandStaysInsideTheLimits()
    {
        repository.Save(new FolderViewSettings { Zoom = 90 });

        Assert.Equal(FolderZoom.Largest, repository.Load().Zoom);
    }

    public void Dispose() => files.Dispose();
}
