using AuraDock.UseCases.Common.Formatting;

namespace AuraDock.Tests.Common;

public sealed class DisplayFormatsTests
{
    private static readonly DateTime Moment = new(2026, 12, 23, 18, 5, 9);

    [Fact]
    public void FollowsTheBrazilianFormats()
    {
        var formats = DisplayFormats.Brazilian;

        Assert.Equal("18:05", formats.FormatTime(Moment));
        Assert.Equal("23/12/2026 18:05", formats.FormatMoment(Moment));
        Assert.Equal("1,5", formats.FormatNumber(1.5, "0.#"));
    }

    [Fact]
    public void FollowsOtherFormats()
    {
        var formats = new DisplayFormats("MM/dd/yyyy", false, DayOfWeek.Monday, ".");

        Assert.Equal("6:05 PM", formats.FormatTime(Moment));
        Assert.Equal("12/23/2026", formats.FormatDate(Moment));
        Assert.Equal("1.5", formats.FormatNumber(1.5, "0.#"));
    }
}
