using AuraDock.Domain.Windowing.Headers;
using AuraDock.Tests.Common;
using AuraDock.UseCases.Windowing.Headers;

namespace AuraDock.Tests.Windowing;

public sealed class CaptionButtonMemoryTests
{
    private static readonly CaptionButtons Real = new(138, 53);

    private readonly ManualClock clock = new(new DateTime(2026, 12, 23, 12, 0, 0));
    private readonly FakeCaptionButtons app = new(138, 53);
    private readonly CaptionButtonMemory memory;

    public CaptionButtonMemoryTests() => memory = new CaptionButtonMemory(clock);

    // An app was measured while it opened, and the buttons of the dock stayed above the ones of the app.
    [Fact]
    public void CorrectsASizeMeasuredWhileTheAppOpened()
    {
        app.Height = 15;
        Assert.Equal(new CaptionButtons(138, 15), Find());
        app.Height = 53;
        PassTime();
        Assert.Equal(Real, Find());
    }

    [Fact]
    public void DoesNotAskAgainRightAway()
    {
        Find();
        var questions = app.Questions;
        Assert.Equal(Real, Find());
        Assert.Equal(questions, app.Questions);
    }

    [Fact]
    public void IgnoresWhatWasMeasuredWhileTheWindowMoved()
    {
        Assert.Null(Find(hasMoved: true));
        PassTime();
        Assert.Equal(Real, Find());
    }

    [Fact]
    public void KeepsTheKnownSizeWhenTheAppStopsAnswering()
    {
        Find();
        app.Answers = false;
        PassTime();
        Assert.Equal(Real, Find());
    }

    [Fact]
    public void LetsGoOfButtonsThatTheAppRemoved()
    {
        Find();
        app.Width = 0;
        PassTime();
        Assert.Null(Find());
    }

    [Fact]
    public void StopsAskingAnAppWithoutButtons()
    {
        app.Width = 0;
        for (var attempt = 0; attempt < 10; attempt++)
        {
            Find();
            PassTime();
        }
        var questions = app.Questions;
        Find();
        Assert.Equal(questions, app.Questions);
    }

    private CaptionButtons? Find(bool hasMoved = false) => memory.Find(1, false, app.CreateScan(), () => hasMoved);

    private void PassTime() => clock.Advance(TimeSpan.FromSeconds(3));
}
