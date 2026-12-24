using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Accounts;

// USER_INFO_3.
[StructLayout(LayoutKind.Sequential)]
internal struct UserInfo
{
    public const uint Administrator = 2;
    public const uint DisabledFlag = 0x2;

    public nint Name;
    public nint Password;
    public uint PasswordSeconds;
    public uint Privilege;
    public nint HomeFolder;
    public nint Comment;
    public uint Flags;
    public nint Script;
    public uint OperatorFlags;
    public nint FullName;
    public nint UserComment;
    public nint Parameters;
    public nint Workstations;
    public uint LastLogon;
    public uint LastLogoff;
    public uint Expiration;
    public uint MaximumStorage;
    public uint UnitsPerWeek;
    public nint LogonHours;
    public uint WrongPasswords;
    public uint LogonCount;
    public nint LogonServer;
    public uint Country;
    public uint CodePage;
    public uint Id;
    public uint GroupId;
    public nint Profile;
    public nint HomeDrive;
    public uint IsPasswordExpired;
}
