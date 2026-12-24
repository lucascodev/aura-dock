using AuraDock.UseCases.Common.Formatting;

namespace AuraDock.UseCases.Notifications;

public static class NotificationTimeFormatter
{

    public static string Format(DateTime receivedAt, DateTime now)
    {
        var age = now - receivedAt;
        if (age.TotalMinutes < 1) return "agora";
        if (age.TotalHours < 1) return $"há {(int)age.TotalMinutes} min";
        var time = RegionalDisplay.Current.FormatTime(receivedAt);
        if (receivedAt.Date == now.Date) return time;
        return receivedAt.Date == now.Date.AddDays(-1) ? $"ontem, {time}" : $"{receivedAt.ToString("d 'de' MMM", Cultures.Brazilian)}, {time}";
    }
}
