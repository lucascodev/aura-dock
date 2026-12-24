namespace AuraDock.UseCases.AppUpdates;

public interface IUpdateInstaller
{
    // A copy that came from the zip has no installer to update it.
    bool CanInstall { get; }

    // Ends with the installer open, and it closes this app. Throws UpdateFailedException.
    Task InstallAsync(ReleaseFile installer);
}
