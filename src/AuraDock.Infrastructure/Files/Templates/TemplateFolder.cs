using AuraDock.Domain.Files;
using AuraDock.Infrastructure.Files.Browsing;
using AuraDock.UseCases.Files.Browsing;
using AuraDock.UseCases.Files.Templates;

namespace AuraDock.Infrastructure.Files.Templates;

public sealed class TemplateFolder(string path) : ITemplateFolder
{
    // The one that Windows has for this, even when the person moved it.
    public TemplateFolder() : this(Environment.GetFolderPath(Environment.SpecialFolder.Templates, Environment.SpecialFolderOption.DoNotVerify))
    {
    }

    public IReadOnlyList<FileItem> GetTemplates() =>
        Directory.Exists(path) ? FileSorter.Sort(new DirectoryInfo(path).EnumerateFiles("*", new EnumerationOptions()).Select(LocalItem.Create), FileSort.Name) : [];

    public string Prepare() => Directory.CreateDirectory(path).FullName;
}
