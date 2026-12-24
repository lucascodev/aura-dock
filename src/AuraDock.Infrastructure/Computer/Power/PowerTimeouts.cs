using System.ComponentModel;
using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Computer.Power;

namespace AuraDock.Infrastructure.Computer.Power;

public sealed class PowerTimeouts : IPowerTimeouts
{
    private const int SecondsPerMinute = 60;
    private static readonly (Guid Group, Guid Setting) Screen = (new("7516b95f-f776-4464-8c53-06167f40cc99"), new("3c0bc021-c8a8-4e07-a973-6b14cbcb2b7e"));
    private static readonly (Guid Group, Guid Setting) Sleep = (new("238c9fa8-0aad-41ed-83f4-97be242c8f20"), new("29f6c1db-86da-48c5-9fdb-f2b67b1f44da"));

    public int GetMinutes(PowerTimeout timeout)
    {
        var plan = GetActivePlan();
        var (group, setting) = GetIdentifiers(timeout);
        Check(PowrProf.PowerReadACValueIndex(0, ref plan, ref group, ref setting, out var seconds));
        return (int)(seconds / SecondsPerMinute);
    }

    public void SetMinutes(PowerTimeout timeout, int minutes)
    {
        var plan = GetActivePlan();
        var (group, setting) = GetIdentifiers(timeout);
        Check(PowrProf.PowerWriteACValueIndex(0, ref plan, ref group, ref setting, (uint)(minutes * SecondsPerMinute)));
        // The new value only takes effect when the plan is activated again.
        Check(PowrProf.PowerSetActiveScheme(0, ref plan));
    }

    private static (Guid Group, Guid Setting) GetIdentifiers(PowerTimeout timeout) => timeout == PowerTimeout.Screen ? Screen : Sleep;

    private static Guid GetActivePlan()
    {
        Check(PowrProf.PowerGetActiveScheme(0, out var pointer));
        try
        {
            return Marshal.PtrToStructure<Guid>(pointer);
        }
        finally
        {
            Marshal.FreeHGlobal(pointer);
        }
    }

    private static void Check(uint result)
    {
        if (result != 0) throw new Win32Exception((int)result);
    }
}
