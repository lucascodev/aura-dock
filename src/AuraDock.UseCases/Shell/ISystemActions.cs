namespace AuraDock.UseCases.Shell;

public interface ISystemActions
{
    void OpenSettings(string page = "");
    void OpenTaskManager();
    void OpenScreenCapture();
    void OpenStore();
    void OpenDiskCleanup();
    void OpenRunDialog();
    // Accepts only pages of the web.
    void OpenAddress(string address);
    void Lock();
    void SignOut();
    void Suspend();
    void Restart();
    void ShutDown();
}
