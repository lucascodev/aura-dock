using AuraDock.Infrastructure.Common.Configuration;

namespace AuraDock.Infrastructure.Tests.Common;

public sealed class ConfigurationFolderTests : IDisposable
{
    private readonly TemporaryFolder files = new();

    [Fact]
    public void UsesTheFolderNextToTheAppWhenThereIsOne()
    {
        var expected = files.CreateFolder("config");

        Assert.Equal(expected, new ConfigurationFolder(files.CreateFolder("app")).FullPath);
    }

    [Fact]
    public void PutsALongLogAside()
    {
        files.CreateFile("config/auradock.log", new string('x', (1024 * 1024) + 1));

        var folder = new ConfigurationFolder(files.CreateFolder("app"));

        Assert.False(File.Exists(folder.LogFile));
        Assert.True(File.Exists(folder.LogFile + ".old"));
    }

    public void Dispose() => files.Dispose();
}
