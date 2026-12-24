using AuraDock.Tests.Common;
using AuraDock.UseCases.Notifications.Quiet;

namespace AuraDock.Tests.Notifications;

// The usual schedule goes from 22:00 to 07:00.
public sealed class DoNotDisturbTests
{
    private readonly QuietModeStub mode = new();
    private readonly ManualClock clock = new(new DateTime(2026, 12, 23, 21, 59, 0));
    private readonly DoNotDisturb quiet;

    public DoNotDisturbTests() => quiet = new DoNotDisturb(mode, mode, clock);

    [Fact]
    public void FollowsTheSchedule()
    {
        TurnScheduleOn();
        Assert.False(mode.IsQuiet);

        MoveTo(new DateTime(2026, 12, 23, 22, 1, 0));
        Assert.True(mode.IsQuiet);

        MoveTo(new DateTime(2026, 12, 24, 7, 0, 1));
        Assert.False(mode.IsQuiet);
    }

    [Fact]
    public void ThePersonHasTheLastWord()
    {
        TurnScheduleOn();
        MoveTo(new DateTime(2026, 12, 23, 22, 1, 0));

        quiet.TurnOff();
        MoveTo(new DateTime(2026, 12, 23, 23, 1, 0));

        Assert.False(mode.IsQuiet);
    }

    [Fact]
    public void RemovingTheScheduleDuringItTurnsQuietOff()
    {
        TurnScheduleOn();
        MoveTo(new DateTime(2026, 12, 23, 23, 0, 0));

        quiet.EditSchedule(schedule => schedule with { HasSchedule = false });

        Assert.False(mode.IsQuiet);
    }

    [Fact]
    public void EndsAfterTheChosenTime()
    {
        quiet.TurnOn(clock.Now.AddHours(1));

        MoveTo(clock.Now.AddMinutes(59));
        Assert.True(mode.IsQuiet);

        MoveTo(clock.Now.AddMinutes(1));
        Assert.False(mode.IsQuiet);
    }

    private void TurnScheduleOn() => quiet.EditSchedule(schedule => schedule with { HasSchedule = true });

    private void MoveTo(DateTime moment)
    {
        clock.Now = moment;
        quiet.Update();
    }
}
