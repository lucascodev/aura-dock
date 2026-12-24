namespace AuraDock.UseCases.Files.Details;

public interface IFileTools
{
    bool HasCodeEditor { get; }
    void OpenWith(string path);
    void OpenElevated(string path);
    void OpenTerminal(string folder, bool isElevated = false);
    void OpenCodeEditor(string path, bool isFolder);
    void ShowProperties(string path);
    void Eject(string drive);
    FileDetails GetDetails(string path);
    Task<FolderSize> MeasureAsync(string path, CancellationToken cancellation);
    Task<string> ComputeHashAsync(string path);
    Task<string?> ReadTextAsync(string path, int maximumLength);
}
