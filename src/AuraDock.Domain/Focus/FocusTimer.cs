namespace AuraDock.Domain.Focus;

public sealed class FocusTimer
{
    private const int StepMinutes = 5;
    private const int MaximumMinutes = 180;
    private DateTime? endsAt;

    public int Minutes { get; private set; } = 30;

    public bool IsRunning => endsAt is not null;

    public void Adjust(int steps) => Minutes = Math.Clamp(Minutes + (steps * StepMinutes), StepMinutes, MaximumMinutes);

    public void Start(DateTime now) => endsAt = now.AddMinutes(Minutes);

    public void Stop() => endsAt = null;

    public TimeSpan GetRemaining(DateTime now)
    {
        if (endsAt is not { } end) return TimeSpan.FromMinutes(Minutes);
        return end > now ? end - now : TimeSpan.Zero;
    }

    public bool TryComplete(DateTime now)
    {
        if (!IsRunning || GetRemaining(now) > TimeSpan.Zero) return false;
        Stop();
        return true;
    }
}
