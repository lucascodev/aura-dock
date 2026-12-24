namespace AuraDock.UseCases.Computer.ScreenColors;

// Warmth goes from 0 to 100.
public sealed record ScreenColorSettings
{
    public ColorFilter Filter { get; init; }
    public NightMode Night { get; init; }
    public int Warmth { get; init; } = 50;
    public int StartHour { get; init; } = 19;
    public int EndHour { get; init; } = 7;

    public bool IsNight(int hour) => Night switch
    {
        NightMode.On => true,
        NightMode.Off => false,
        _ when StartHour <= EndHour => hour >= StartHour && hour < EndHour,
        _ => hour >= StartHour || hour < EndHour
    };
}
