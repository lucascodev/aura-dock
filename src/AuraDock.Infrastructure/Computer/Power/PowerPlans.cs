using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Computer.Power;

namespace AuraDock.Infrastructure.Computer.Power;

public sealed class PowerPlans : IPowerPlans
{
    private const uint SchemeAccess = 16;

    private static readonly Dictionary<PowerMode, Guid> Modes = new()
    {
        [PowerMode.Efficiency] = new("961CC777-2547-4F9D-8174-7D86181B8A7A"),
        [PowerMode.Balanced] = Guid.Empty,
        [PowerMode.Performance] = new("DED574B5-45A0-4F42-8737-46345C09C238")
    };

    public PowerMode? GetMode()
    {
        try
        {
            if (PowrProf.PowerGetEffectiveOverlayScheme(out var current) != 0) return null;
            foreach (var (mode, id) in Modes)
            {
                if (id == current) return mode;
            }
            return null;
        }
        catch (EntryPointNotFoundException)
        {
            return null;
        }
    }

    public void SetMode(PowerMode mode) => Check(PowrProf.PowerSetActiveOverlayScheme(Modes[mode]));

    public IReadOnlyList<PowerPlan> GetPlans()
    {
        var active = GetActive();
        var plans = new List<PowerPlan>();
        var size = (uint)Marshal.SizeOf<Guid>();
        for (uint index = 0; PowrProf.PowerEnumerate(0, 0, 0, SchemeAccess, index, out var id, ref size) == 0; index++)
        {
            plans.Add(new PowerPlan(id, ReadName(id), id == active));
        }
        return plans;
    }

    public void SetPlan(PowerPlan plan)
    {
        var id = plan.Id;
        Check(PowrProf.PowerSetActiveScheme(0, ref id));
    }

    private static Guid GetActive()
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

    private static string ReadName(Guid plan)
    {
        var buffer = new byte[512];
        var size = (uint)buffer.Length;
        return PowrProf.PowerReadFriendlyName(0, ref plan, 0, 0, buffer, ref size) == 0
            ? Encoding.Unicode.GetString(buffer, 0, (int)size).TrimEnd('\0')
            : T("Unnamed plan");
    }

    private static void Check(uint result)
    {
        if (result != 0) throw new Win32Exception((int)result);
    }
}
