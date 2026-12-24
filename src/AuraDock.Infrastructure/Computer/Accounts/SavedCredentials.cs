using System.ComponentModel;
using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Accounts;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native;
using AuraDock.UseCases.Computer.Accounts;

namespace AuraDock.Infrastructure.Computer.Accounts;

public sealed class SavedCredentials : ISavedCredentials
{
    public IReadOnlyList<SavedCredential> GetAll()
    {
        if (!AdvApi32.CredEnumerateW(null, 0, out var count, out var buffer)) return [];
        try
        {
            return Enumerable.Range(0, (int)count)
                .Select(index => Marshal.PtrToStructure<StoredCredential>(Marshal.ReadIntPtr(buffer, index * nint.Size)))
                .Select(credential => new SavedCredential(NativeText.Read(credential.Target), credential.Type, NativeText.Read(credential.UserName), ReadDate(credential.LastWritten)))
                .OrderBy(credential => credential.Name, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }
        finally
        {
            AdvApi32.CredFree(buffer);
        }
    }

    public void Remove(SavedCredential credential)
    {
        if (!AdvApi32.CredDeleteW(credential.Target, credential.Kind, 0)) throw new Win32Exception();
    }

    private static DateTime ReadDate(System.Runtime.InteropServices.ComTypes.FILETIME time) => DateTime.FromFileTime(((long)time.dwHighDateTime << 32) | (uint)time.dwLowDateTime);
}
