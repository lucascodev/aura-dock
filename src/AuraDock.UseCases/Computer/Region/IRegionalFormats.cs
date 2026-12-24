namespace AuraDock.UseCases.Computer.Region;

public interface IRegionalFormats
{
    event Action? Changed;
    string ShortDate { get; set; }
    bool Uses24Hours { get; set; }
    DayOfWeek FirstDay { get; set; }
    NumberFormat Numbers { get; set; }
    TimeZoneChoice TimeZone { get; }
    IReadOnlyList<TimeZoneChoice> GetTimeZones();
    Task SetTimeZoneAsync(string id);
}
