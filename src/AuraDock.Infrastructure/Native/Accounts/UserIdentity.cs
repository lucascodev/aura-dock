using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Accounts;

// USER_INFO_24.
[StructLayout(LayoutKind.Sequential)]
internal struct UserIdentity
{
    public int IsInternet;
    public uint Flags;
    public nint Provider;
    public nint Principal;
    public nint Identifier;
}
