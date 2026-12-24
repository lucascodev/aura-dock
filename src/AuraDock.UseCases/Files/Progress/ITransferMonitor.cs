namespace AuraDock.UseCases.Files.Progress;

public interface ITransferMonitor
{
    event Action? Started;

    void Start();

    // Gives the windows of the transfers back to Windows.
    void Stop();

    TransferReading Read();
    void TogglePause(string id);
    void Cancel(string id);
}
