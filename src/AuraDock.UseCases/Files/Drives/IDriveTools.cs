using AuraDock.Domain.Files.Drives;

namespace AuraDock.UseCases.Files.Drives;

public interface IDriveTools
{
    // None for a path that is not a whole drive.
    DriveOptions GetOptions(string path);
    string GetLabel(string drive);
    Task RenameAsync(string drive, string label);
    // Opens the window of Windows, where the person chooses and confirms, and ends when it closes.
    Task FormatAsync(string drive);
    void Eject(string drive);
}
