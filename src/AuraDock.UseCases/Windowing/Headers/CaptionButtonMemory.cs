using AuraDock.Domain.Windowing.Headers;

namespace AuraDock.UseCases.Windowing.Headers;

// Measuring asks the app dozens of questions, so the result is kept and only checked from time to time.
public sealed class CaptionButtonMemory(TimeProvider clock)
{
    private const int MaximumAttempts = 6;
    private static readonly TimeSpan CheckInterval = TimeSpan.FromSeconds(2);

    private readonly Dictionary<(nint Window, bool IsMaximized), Entry> entries = [];

    private sealed record Entry(CaptionButtons? Buttons, int FailedAttempts, DateTimeOffset Time);

    public CaptionButtons? Find(nint window, bool isMaximized, CaptionButtonScan scan, Func<bool> hasMoved)
    {
        var key = (window, isMaximized);
        var last = entries.GetValueOrDefault(key);
        if (last is not null && !NeedsCheck(last)) return last.Buttons;

        var buttons = Check(last?.Buttons, scan, hasMoved);
        var failedAttempts = buttons is null ? (last?.FailedAttempts ?? 0) + 1 : 0;
        entries[key] = new Entry(buttons, failedAttempts, clock.GetUtcNow());
        return buttons;
    }

    public void Forget(Predicate<nint> isGone)
    {
        foreach (var key in entries.Keys.Where(key => isGone(key.Window)).ToList()) entries.Remove(key);
    }

    // An app that is still opening may not answer yet, and one without buttons never will.
    private bool NeedsCheck(Entry entry) =>
        entry.FailedAttempts < MaximumAttempts && clock.GetUtcNow() - entry.Time >= CheckInterval;

    // The app can be measured while it opens or change its header later, so a known size is not kept forever.
    private static CaptionButtons? Check(CaptionButtons? known, CaptionButtonScan scan, Func<bool> hasMoved)
    {
        if (known is not null && scan.Matches(known)) return known;
        var measured = scan.Measure();
        // A window that moved or did not answer in the middle gives a wrong size.
        return scan.IsComplete && !hasMoved() ? measured : known;
    }
}
