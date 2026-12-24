using System.Globalization;
using AuraDock.UseCases.Computer.Region;

namespace AuraDock.UseCases.Common.Formatting;

public sealed record DisplayFormats(string ShortDate, bool Uses24Hours, DayOfWeek FirstDay, string DecimalSign)
{
    public static readonly DisplayFormats Brazilian = new("dd/MM/yyyy", true, DayOfWeek.Sunday, ",");
    private static readonly CultureInfo Neutral = CultureInfo.InvariantCulture;

    public static DisplayFormats Read(IRegionalFormats source) => new(
        source.ShortDate.Length > 1 ? source.ShortDate : Brazilian.ShortDate,
        source.Uses24Hours,
        source.FirstDay,
        source.Numbers.Decimal is { Length: > 0 } sign ? sign : Brazilian.DecimalSign);

    public string FormatTime(DateTime moment, bool withSeconds = false) =>
        moment.ToString((Uses24Hours, withSeconds) switch
        {
            (true, false) => "HH:mm",
            (true, true) => "HH:mm:ss",
            (false, false) => "h:mm tt",
            _ => "h:mm:ss tt"
        }, Neutral);

    public string FormatDate(DateTime moment)
    {
        try
        {
            return moment.ToString(ShortDate, Neutral);
        }
        catch (FormatException)
        {
            return moment.ToString(Brazilian.ShortDate, Neutral);
        }
    }

    public string FormatMoment(DateTime moment) => $"{FormatDate(moment)} {FormatTime(moment)}";

    public string FormatNumber(double value, string format) => value.ToString(format, Neutral).Replace(".", DecimalSign);
}
