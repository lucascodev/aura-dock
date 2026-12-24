namespace AuraDock.UseCases.Computer.Updates;

public interface IUpdatePause
{
    // Null when the updates are not paused.
    DateTime? GetEnd();
    // Both ask for permission of an administrator.
    Task PauseAsync(int days);
    Task ResumeAsync();
}
