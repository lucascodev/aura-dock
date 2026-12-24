using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.ShellObjects;

// Not documented by Microsoft. Only the first two members are used, and they are the ones known to be the same in every version.
[ComImport, Guid("6BFF4732-81EC-4FFB-AE67-B6C1BC29631F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IQuietHoursSettings
{
    void GetUserSelectedProfile([MarshalAs(UnmanagedType.LPWStr)] out string profile);
    void SetUserSelectedProfile([MarshalAs(UnmanagedType.LPWStr)] string profile);
}
