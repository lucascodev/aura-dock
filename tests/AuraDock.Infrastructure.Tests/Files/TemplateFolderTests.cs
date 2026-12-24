using AuraDock.Infrastructure.Files.Templates;
using AuraDock.Infrastructure.Tests.Common;

namespace AuraDock.Infrastructure.Tests.Files;

public sealed class TemplateFolderTests : IDisposable
{
    private readonly TemporaryFolder files = new();

    [Fact]
    public void ShowsTheFilesInTheOrderOfTheirNames()
    {
        files.CreateFile("templates/Letter 10.docx", "");
        files.CreateFile("templates/Letter 2.docx", "");
        files.CreateFile("templates/desktop.ini", "");
        files.CreateFile("templates/folder/Inside.txt", "");
        File.SetAttributes(files.GetPath("templates/desktop.ini"), FileAttributes.Hidden | FileAttributes.System);

        var templates = new TemplateFolder(files.GetPath("templates")).GetTemplates();

        Assert.Equal(["Letter 2.docx", "Letter 10.docx"], templates.Select(template => template.Name).ToList());
    }

    [Fact]
    public void AFolderThatIsNotThereHasNoTemplatesUntilItIsPrepared()
    {
        var path = files.GetPath("missing");
        var folder = new TemplateFolder(path);

        Assert.Empty(folder.GetTemplates());
        Assert.Equal(path, folder.Prepare());
        Assert.True(Directory.Exists(path));
    }

    public void Dispose() => files.Dispose();
}
