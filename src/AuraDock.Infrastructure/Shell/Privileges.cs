using System.Security.Principal;
using AuraDock.Infrastructure.Native.Libraries;

namespace AuraDock.Infrastructure.Shell;

public static class Privileges
{
    private const int ElevationType = 18;
    private const int FullElevation = 2;

    // False where the control of Windows is off, because then every program runs like this and there is no other way to open.
    public static bool IsRaised()
    {
        using var identity = WindowsIdentity.GetCurrent();
        return AdvApi32.GetTokenInformation(identity.Token, ElevationType, out var type, sizeof(int), out _) && type == FullElevation;
    }
}
