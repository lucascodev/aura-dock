using System.Globalization;
using AuraDock.Infrastructure.Common.Processes;
using AuraDock.UseCases.Computer.Updates;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Computer.Updates;

public sealed class UpdatePause(TimeProvider clock) : IUpdatePause
{
    private const string SettingsKey = @"SOFTWARE\Microsoft\WindowsUpdate\UX\Settings";
    private const string EndValue = "PauseUpdatesExpiryTime";
    private const string DateFormat = "yyyy-MM-ddTHH:mm:ssZ";
    // Windows accepts up to five weeks.
    private const int MaximumDays = 35;
    private static readonly string[] StartValues = ["PauseUpdatesStartTime", "PauseFeatureUpdatesStartTime", "PauseQualityUpdatesStartTime"];
    private static readonly string[] EndValues = [EndValue, "PauseFeatureUpdatesEndTime", "PauseQualityUpdatesEndTime"];

    public DateTime? GetEnd()
    {
        using var key = Registry.LocalMachine.OpenSubKey(SettingsKey);
        if (key?.GetValue(EndValue) is not string text || !DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var end)) return null;
        return end > clock.GetUtcNow() ? end.LocalDateTime : null;
    }

    public Task PauseAsync(int days)
    {
        var start = clock.GetUtcNow();
        var end = start.AddDays(Math.Clamp(days, 1, MaximumDays));
        var commands = StartValues.Select(name => CreateWrite(name, start)).Concat(EndValues.Select(name => CreateWrite(name, end)));
        return Elevation.RunScriptAsync(string.Join("; ", commands), "As atualizações não puderam ser pausadas.");
    }

    public Task ResumeAsync() => Elevation.RunScriptAsync(
        $"Remove-ItemProperty -Path 'HKLM:\\{SettingsKey}' -Name {string.Join(',', StartValues.Concat(EndValues))} -ErrorAction SilentlyContinue",
        "As atualizações não puderam ser retomadas.");

    private static string CreateWrite(string name, DateTimeOffset date) =>
        $"Set-ItemProperty -Path 'HKLM:\\{SettingsKey}' -Name {name} -Value '{date.UtcDateTime.ToString(DateFormat, CultureInfo.InvariantCulture)}' -Type String";
}
