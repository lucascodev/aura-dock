using AuraDock.UseCases.Common.Reliability;

namespace AuraDock.Tests.Common;

public sealed class FailureToleranceTests
{
    [Fact]
    public void StopsAtTheFifthFailureInOneMinute()
    {
        var clock = new ManualClock(new DateTime(2026, 1, 1));
        var tolerance = new FailureTolerance(clock);

        var answers = Enumerable.Range(0, 5).Select(_ => tolerance.CanContinue()).ToList();

        Assert.Equal([true, true, true, true, false], answers);
    }

    [Fact]
    public void ForgetsOldFailures()
    {
        var clock = new ManualClock(new DateTime(2026, 1, 1));
        var tolerance = new FailureTolerance(clock);
        for (var i = 0; i < 4; i++) tolerance.CanContinue();

        clock.Advance(TimeSpan.FromMinutes(2));

        Assert.True(tolerance.CanContinue());
    }
}
