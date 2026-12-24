namespace AuraDock.UseCases.Files.Browsing;

public interface INetworkConnections
{
    void OpenMapDriveDialog();
    void DisconnectDrive(string drive);
    Task SignInAsync(string path);
}
