namespace AuraDock.UseCases.Computer.Accounts;

public interface ISavedCredentials
{
    IReadOnlyList<SavedCredential> GetAll();
    void Remove(SavedCredential credential);
}
