namespace AuraDock.UseCases.Terminal.Sessions;

public interface ITerminalConnection : IDisposable
{
    // Both arrive from another thread.
    event Action<string>? Received;
    event Action<int>? Exited;

    void Start();
    void Send(string text);
    void Resize(int columns, int rows);
}
