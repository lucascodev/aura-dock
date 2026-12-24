using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Accounts;

[StructLayout(LayoutKind.Sequential)]
internal struct StoredCredential
{
    public uint Flags;
    public int Type;
    public nint Target;
    public nint Comment;
    public System.Runtime.InteropServices.ComTypes.FILETIME LastWritten;
    public uint SecretLength;
    public nint Secret;
    public uint Persistence;
    public uint AttributeCount;
    public nint Attributes;
    public nint Alias;
    public nint UserName;
}
