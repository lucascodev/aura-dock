namespace AuraDock.UseCases.Files.Locations;

public interface IPersonalFolders
{
    string GetPath(PersonalFolder folder);
    // Only changes where Windows and the apps look. The files stay where they are.
    void SetPath(PersonalFolder folder, string path);
    // What is inside a folder, without the links that Windows keeps for old programs.
    IReadOnlyList<string> GetContent(string path);
}
