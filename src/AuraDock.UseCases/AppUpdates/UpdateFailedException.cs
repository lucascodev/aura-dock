namespace AuraDock.UseCases.AppUpdates;

// The message is shown to the person.
public sealed class UpdateFailedException(string message, Exception? cause = null) : Exception(message, cause);
