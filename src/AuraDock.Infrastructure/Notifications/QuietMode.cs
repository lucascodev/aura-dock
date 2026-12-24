using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.ShellObjects;
using AuraDock.UseCases.Notifications.Quiet;

namespace AuraDock.Infrastructure.Notifications;

public sealed class QuietMode(Action<string> log) : IQuietMode
{
    private const string Everything = "Microsoft.QuietHoursProfile.Unrestricted";
    private const string OnlyPriority = "Microsoft.QuietHoursProfile.PriorityOnly";
    private static readonly Guid SettingsClass = new("F53321FA-34F8-4B7F-B9A3-361877CB94CF");

    public bool? IsOn()
    {
        var profile = "";
        return Use(settings => settings.GetUserSelectedProfile(out profile)) ? !profile.Equals(Everything, StringComparison.OrdinalIgnoreCase) : null;
    }

    public void Set(bool isOn) => Use(settings => settings.SetUserSelectedProfile(isOn ? OnlyPriority : Everything));

    private bool Use(Action<IQuietHoursSettings> action)
    {
        object? instance = null;
        try
        {
            instance = Activator.CreateInstance(Type.GetTypeFromCLSID(SettingsClass)!);
            if (instance is not IQuietHoursSettings settings) return false;
            action(settings);
            return true;
        }
        // Called by a timer, where any failure left alone would close the app.
        catch (Exception exception)
        {
            log($"Do Not Disturb: Windows did not answer, 0x{exception.HResult:X8}");
            return false;
        }
        finally
        {
            if (instance is not null) Marshal.ReleaseComObject(instance);
        }
    }
}
