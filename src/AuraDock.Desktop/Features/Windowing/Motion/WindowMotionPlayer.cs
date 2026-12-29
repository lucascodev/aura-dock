using System.Diagnostics;
using System.Windows.Media;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Windowing.Previews;

namespace AuraDock.Desktop.Features.Windowing.Motion;

internal sealed class WindowMotionPlayer(IWindowThumbnails thumbnails, IScreenPictures screen) : IDisposable
{
    private const double MaximumWaitMs = 400;
    private const double RepaintMs = 150;
    // What the stage draws takes a moment to reach the screen, and only then can what is over or under it go away.
    private const int FramesToDraw = 3;

    private readonly Stopwatch clock = new();
    private ThumbnailStage? stage;
    private IWindowThumbnail? thumbnail;
    private WindowMotion? motion;
    private Phase phase;
    private double scale = 1;
    private int frames;

    private enum Phase { Covering, Waiting, Moving, Repainting }

    // The scale of the screen is only known after the first theme prepares the stage, and it can change later.
    public void Fit(double screenScale)
    {
        scale = screenScale;
        stage?.Fit(scale);
    }

    public void Prepare()
    {
        if (stage is not null) return;
        stage = new ThumbnailStage(scale);
        stage.Show();
    }

    // Windows keeps the image of a window that is minimizing, and it can be read once it is on the stage.
    public WindowPicture? TryCapture(nint window, ScreenRect bounds, ScreenRect visible)
    {
        if (stage is null || motion is not null) return null;
        thumbnail = thumbnails.TryCreate(stage.Handle, window);
        if (thumbnail is null) return null;
        thumbnail.Place(bounds, 1);
        stage.Enter();
        screen.WaitForScreen();
        return screen.TryRead(visible);
    }

    public bool TryPlay(WindowMotion next)
    {
        if (stage is null || motion is not null) return false;
        if (next.Picture is null) thumbnail ??= thumbnails.TryCreate(stage.Handle, next.Window);
        if (next.Picture is null && thumbnail is null)
        {
            stage.Leave();
            return false;
        }

        motion = next;
        if (next.Picture is { } picture) stage.Genie.Open(picture.Picture, picture.GetRows(0), next.GetOpacity(0));
        else thumbnail!.Place(next.GetBounds(0), next.GetOpacity(0));
        stage.Enter();
        frames = 0;
        Enter(Phase.Covering);
        CompositionTarget.Rendering -= OnFrame;
        CompositionTarget.Rendering += OnFrame;
        return true;
    }

    public void Dispose()
    {
        Finish();
        Leave();
        stage?.Close();
        stage = null;
    }

    private void OnFrame(object? sender, EventArgs arguments)
    {
        frames++;
        if (motion is null)
        {
            if (frames > FramesToDraw) Leave();
            return;
        }
        var elapsed = clock.Elapsed.TotalMilliseconds;
        switch (phase)
        {
            case Phase.Covering when IsDrawn:
                if (motion.Picture is not null) RemoveThumbnail();
                Enter(Phase.Waiting);
                motion.Started?.Invoke();
                break;
            case Phase.Waiting when motion.IsReady() || elapsed > MaximumWaitMs:
                Enter(Phase.Moving);
                break;
            case Phase.Moving:
                Move(Math.Min(1, elapsed / motion.DurationMs));
                break;
            case Phase.Repainting when elapsed > RepaintMs:
                Finish();
                break;
        }
    }

    private bool IsDrawn => motion?.Picture is null || frames > FramesToDraw;

    private void Move(double progress)
    {
        var opacity = motion!.GetOpacity(progress);
        if (motion.Picture is { } picture) stage!.Genie.Move(picture.GetRows(progress), opacity);
        else thumbnail!.Place(motion.GetBounds(progress), opacity);
        if (progress < 1) return;
        if (motion.Arrived is null)
        {
            Finish();
            return;
        }
        motion.Arrived();
        Enter(Phase.Repainting);
    }

    private void Enter(Phase next)
    {
        phase = next;
        clock.Restart();
    }

    private void RemoveThumbnail()
    {
        thumbnail?.Dispose();
        thumbnail = null;
    }

    // The stage keeps its last image while it is off screen and would show it again next time, so it is drawn empty before it leaves.
    private void Finish()
    {
        stage?.Genie.Clear();
        RemoveThumbnail();
        motion = null;
        frames = 0;
    }

    private void Leave()
    {
        CompositionTarget.Rendering -= OnFrame;
        stage?.Leave();
    }
}
