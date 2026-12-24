using AuraDock.Domain.Windowing;
using AuraDock.Domain.Windowing.Headers;

namespace AuraDock.Tests.Windowing;

// A window that answers where its three buttons are, as an app does.
internal sealed class FakeCaptionButtons(int width, int height)
{
    private static readonly ScreenRect Window = new(100, 50, 1200, 800);

    public int Width { get; set; } = width;
    public int Height { get; set; } = height;
    public bool Answers { get; set; } = true;
    public int Questions { get; private set; }

    public CaptionButtonScan CreateScan() => new(Window, Answer);

    private CaptionButton? Answer(int x, int y)
    {
        Questions++;
        if (!Answers) return null;
        var fromRight = (int)Window.Right - x;
        if (fromRight <= 0 || fromRight > Width || y < Window.Top || y >= Window.Top + Height) return CaptionButton.None;
        return fromRight <= Width / 3 ? CaptionButton.Close : fromRight <= Width * 2 / 3 ? CaptionButton.Maximize : CaptionButton.Minimize;
    }
}
