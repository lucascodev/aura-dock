namespace AuraDock.Domain.Windowing.Headers;

// Finds the buttons of a window by asking what is at each point. The answer is null when the app does not reply.
public sealed class CaptionButtonScan(ScreenRect window, Func<int, int, CaptionButton?> ask)
{
    private const int ResizeBorder = 14;
    private const int Step = 2;
    private const int MaximumWidth = 400;
    private const int MaximumHeight = 80;

    private readonly int right = (int)window.Right;
    private readonly int top = (int)window.Top;

    private int InsideX => right - ResizeBorder;
    private int InsideY => top + ResizeBorder;

    // Without every reply, what was measured cannot be trusted.
    public bool IsComplete { get; private set; } = true;

    public CaptionButtons? Measure()
    {
        if (Ask(InsideX, InsideY) != CaptionButton.Close) return null;

        var left = InsideX;
        var foundMinimize = false;
        while (right - left < MaximumWidth && Ask(left - Step, InsideY) is var button && button != CaptionButton.None)
        {
            foundMinimize |= button == CaptionButton.Minimize;
            left -= Step;
        }
        if (!foundMinimize) return null;
        // The search advances two pixels at a time and can stop one short of the edge.
        if (Ask(left - 1, InsideY) == CaptionButton.Minimize) left--;

        var bottom = InsideY;
        while (bottom - top < MaximumHeight && Ask(InsideX, bottom + 1) == CaptionButton.Close) bottom++;
        return new CaptionButtons(right - left, bottom + 1 - top);
    }

    // Only the edges are asked about, because this runs often.
    public bool Matches(CaptionButtons buttons)
    {
        var left = right - buttons.Width;
        var bottom = top + buttons.Height;
        return Ask(left, InsideY) == CaptionButton.Minimize
            && Ask(InsideX, bottom - 1) == CaptionButton.Close
            && (buttons.Width >= MaximumWidth || Ask(left - 1, InsideY) == CaptionButton.None)
            && (buttons.Height > MaximumHeight || Ask(InsideX, bottom) != CaptionButton.Close);
    }

    private CaptionButton Ask(int x, int y)
    {
        var answer = ask(x, y);
        if (answer is null) IsComplete = false;
        return answer ?? CaptionButton.None;
    }
}
