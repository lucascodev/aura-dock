namespace AuraDock.UseCases.Computer.Accounts;

public interface IAccounts
{
    event Action? Changed;
    Task<AccountProfile> GetCurrentAsync();
    IReadOnlyList<OtherAccount> GetOthers();
    // The photo is only used by Aura Dock. Without one, the photo of Windows is shown.
    void SetPhoto(string path);
    void RemovePhoto();
    // These ask for permission of an administrator.
    Task RenameAsync(string fullName);
    Task AddAsync(string name);
    Task SetEnabledAsync(string name, bool isEnabled);
    Task RemoveAsync(string name);
}
