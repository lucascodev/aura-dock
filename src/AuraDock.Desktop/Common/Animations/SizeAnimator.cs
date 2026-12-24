using System.Windows.Media;

namespace AuraDock.Desktop.Common.Animations;

internal sealed class SizeAnimator(Action<int, double> applySize)
{
    private const double SettledDifference = 0.2;

    private double[] current = [];
    private double[] target = [];
    private double timeConstant;
    private TimeSpan lastFrame;
    private bool isRunning;

    public event Action? FrameApplied;

    public void Reset(int count, double size)
    {
        Stop();
        current = Enumerable.Repeat(size, count).ToArray();
        target = [.. current];
        for (var i = 0; i < count; i++) applySize(i, size);
    }

    public void MoveTo(IReadOnlyList<double> sizes, double durationMs)
    {
        target = [.. sizes];
        timeConstant = durationMs / 3;
        if (timeConstant <= 0)
        {
            Stop();
            Apply(1);
            return;
        }
        if (isRunning) return;
        isRunning = true;
        lastFrame = TimeSpan.Zero;
        CompositionTarget.Rendering += OnFrame;
    }

    private void OnFrame(object? sender, EventArgs arguments)
    {
        var now = ((RenderingEventArgs)arguments).RenderingTime;
        if (now == lastFrame) return;
        var elapsed = lastFrame == TimeSpan.Zero ? 16 : (now - lastFrame).TotalMilliseconds;
        lastFrame = now;
        if (Apply(1 - Math.Exp(-elapsed / timeConstant))) Stop();
    }

    private bool Apply(double progress)
    {
        var isSettled = true;
        for (var i = 0; i < current.Length; i++)
        {
            var difference = target[i] - current[i];
            var isClose = Math.Abs(difference) < SettledDifference;
            current[i] = isClose ? target[i] : current[i] + (difference * progress);
            isSettled &= isClose;
            applySize(i, current[i]);
        }
        FrameApplied?.Invoke();
        return isSettled;
    }

    private void Stop()
    {
        if (!isRunning) return;
        isRunning = false;
        CompositionTarget.Rendering -= OnFrame;
    }
}
