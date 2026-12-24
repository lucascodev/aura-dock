using AuraDock.UseCases.Terminal.Shells;

namespace AuraDock.Desktop.Features.Terminal;

internal static class TerminalProfiles
{
    public static string Home => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    public static IReadOnlyList<TerminalProfile> GetAll(TerminalServices services) => [.. services.Launcher.FindInstalled(), .. services.Preferences.Settings.CustomProfiles];

    public static TerminalProfile GetDefault(TerminalServices services)
    {
        var all = GetAll(services);
        return all.FirstOrDefault(profile => profile.Id == services.Preferences.Settings.DefaultProfile) ?? all[0];
    }
}
