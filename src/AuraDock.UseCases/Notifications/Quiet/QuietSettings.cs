namespace AuraDock.UseCases.Notifications.Quiet;

public sealed record QuietSettings
{
    // Set when the person chose a time to come back.
    public DateTime? Until { get; init; }
    public bool HasSchedule { get; init; }
    public int StartHour { get; init; } = 22;
    public int EndHour { get; init; } = 7;
    // Remembered so that a change made by hand during the schedule is respected until the next turn.
    public bool WasInside { get; init; }

    public bool IsInside(int hour) => HasSchedule && StartHour != EndHour && (StartHour < EndHour ? hour >= StartHour && hour < EndHour : hour >= StartHour || hour < EndHour);
}
