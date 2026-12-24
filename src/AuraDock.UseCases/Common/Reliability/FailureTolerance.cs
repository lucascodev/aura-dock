namespace AuraDock.UseCases.Common.Reliability;

// One failure should not take the dock away, but one that keeps repeating means that something is really broken.
public sealed class FailureTolerance(TimeProvider clock)
{
    private const int Maximum = 5;
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);
    private readonly Queue<DateTimeOffset> failures = new();

    public bool CanContinue()
    {
        var now = clock.GetUtcNow();
        failures.Enqueue(now);
        while (now - failures.Peek() > Window) failures.Dequeue();
        return failures.Count < Maximum;
    }
}
