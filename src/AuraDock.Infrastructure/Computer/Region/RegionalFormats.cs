using System.ComponentModel;
using System.Globalization;
using System.Text;
using AuraDock.Infrastructure.Common.Processes;
using AuraDock.Infrastructure.Common.Settings;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Computer.Region;

namespace AuraDock.Infrastructure.Computer.Region;

public sealed class RegionalFormats : IRegionalFormats
{
    private const uint User = 0x0400;
    private const uint DecimalSign = 0x0E;
    private const uint ThousandSign = 0x0F;
    private const uint ShortDateFormat = 0x1F;
    private const uint Morning = 0x28;
    private const uint Afternoon = 0x29;
    private const uint ShortTimeFormat = 0x79;
    private const uint TimeFormat = 0x1003;
    private const uint FirstDayOfWeek = 0x100C;

    public event Action? Changed;

    public string ShortDate
    {
        get => Read(ShortDateFormat);
        set => Write((ShortDateFormat, value));
    }

    public bool Uses24Hours
    {
        get => Read(TimeFormat).Contains('H');
        set
        {
            if (value) Write((TimeFormat, "HH:mm:ss"), (ShortTimeFormat, "HH:mm"));
            // In Brazil these names are empty, and without them 7:00 could be either one.
            else Write((TimeFormat, "h:mm:ss tt"), (ShortTimeFormat, "h:mm tt"), (Morning, "AM"), (Afternoon, "PM"));
        }
    }

    // Windows counts from Monday and .NET from Sunday.
    public DayOfWeek FirstDay
    {
        get => int.TryParse(Read(FirstDayOfWeek), out var day) ? (DayOfWeek)((day + 1) % 7) : DayOfWeek.Sunday;
        set => Write((FirstDayOfWeek, (((int)value + 6) % 7).ToString(CultureInfo.InvariantCulture)));
    }

    public NumberFormat Numbers
    {
        get => new(Read(DecimalSign), Read(ThousandSign));
        set => Write((DecimalSign, value.Decimal), (ThousandSign, value.Thousand));
    }

    public TimeZoneChoice TimeZone
    {
        get
        {
            TimeZoneInfo.ClearCachedData();
            return new TimeZoneChoice(TimeZoneInfo.Local.Id, TimeZoneInfo.Local.DisplayName);
        }
    }

    public IReadOnlyList<TimeZoneChoice> GetTimeZones() => TimeZoneInfo.GetSystemTimeZones().Select(zone => new TimeZoneChoice(zone.Id, zone.DisplayName)).ToList();

    public async Task SetTimeZoneAsync(string id)
    {
        if (await SystemProgram.RunAsync(SystemProgram.GetPath("tzutil.exe"), "/s", id) != 0) throw new InvalidOperationException(T("The time zone could not be changed."));
        TimeZoneInfo.ClearCachedData();
        Changed?.Invoke();
    }

    private static string Read(uint type)
    {
        var text = new StringBuilder(80);
        Kernel32.GetLocaleInfoW(User, type, text, text.Capacity);
        return text.ToString();
    }

    private void Write(params (uint Type, string Value)[] values)
    {
        foreach (var (type, value) in values)
        {
            if (!Kernel32.SetLocaleInfoW(User, type, value)) throw new Win32Exception();
        }
        CultureInfo.CurrentCulture.ClearCachedData();
        SettingsBroadcast.Announce(SettingsBroadcast.Region);
        Changed?.Invoke();
    }
}
