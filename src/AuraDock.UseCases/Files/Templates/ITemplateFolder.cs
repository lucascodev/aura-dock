using AuraDock.Domain.Files;

namespace AuraDock.UseCases.Files.Templates;

// The files that the person keeps as a start for new documents.
public interface ITemplateFolder
{
    IReadOnlyList<FileItem> GetTemplates();
    // Creates the folder when it is not there, and returns its path.
    string Prepare();
}
