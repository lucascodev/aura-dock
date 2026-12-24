namespace AuraDock.UseCases.Files.Browsing;

public interface IFolderViewRepository
{
    FolderViewSettings Load();
    void Save(FolderViewSettings settings);
}
