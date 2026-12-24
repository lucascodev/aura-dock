using AuraDock.Tests.Common;
using AuraDock.UseCases.AppUpdates;

namespace AuraDock.Tests.AppUpdates;

public sealed class UpdateNoticeTests
{
    private readonly UpdateStub stub = new() { Latest = "0.2.0" };
    private readonly ManualClock clock = new(new DateTime(2026, 12, 23, 9, 0, 0));
    private readonly List<string> found = [];

    [Fact]
    public async Task DoesNotReachTheInternetUntilItIsTurnedOn()
    {
        await Create().UpdateAsync();

        Assert.Equal(0, stub.SearchCount);
    }

    [Fact]
    public async Task SearchesOnceADay()
    {
        var notice = Create(isOn: true);

        await notice.UpdateAsync();
        clock.Advance(TimeSpan.FromHours(23));
        await notice.UpdateAsync();
        Assert.Equal(1, stub.SearchCount);

        clock.Advance(TimeSpan.FromHours(1));
        await notice.UpdateAsync();
        Assert.Equal(2, stub.SearchCount);
    }

    [Fact]
    public async Task AnnouncesEachVersionOnce()
    {
        await Create(isOn: true).UpdateAsync();
        clock.Advance(TimeSpan.FromDays(1));
        // Opening the app again must not repeat it.
        await Create().UpdateAsync();
        Assert.Equal(["0.2.0"], found);

        stub.Latest = "0.3.0";
        clock.Advance(TimeSpan.FromDays(1));
        await Create().UpdateAsync();
        Assert.Equal(["0.2.0", "0.3.0"], found);
    }

    [Fact]
    public async Task TriesAgainAfterAFailure()
    {
        var notice = Create(isOn: true);
        stub.IsOffline = true;
        await notice.UpdateAsync();
        Assert.Single(stub.Messages);
        Assert.Empty(found);

        stub.IsOffline = false;
        clock.Advance(TimeSpan.FromHours(1));
        await notice.UpdateAsync();
        Assert.Single(found);
    }

    private UpdateNotice Create(bool? isOn = null)
    {
        var notice = new UpdateNotice(new UpdateSearch(stub, "0.1.0"), stub, stub, clock);
        if (isOn is { } value) notice.IsOn = value;
        notice.Found += release => found.Add(release.Version.ToString());
        return notice;
    }
}
