using System.Windows;
using System.Windows.Media;

namespace AuraDock.Desktop.Features.Terminal.Painting;

// Lines and blocks are drawn instead of written, because letters of a font leave gaps between the rows.
internal static class BoxPainter
{
    private const int FirstLine = 0x2500;
    private const int FirstBlock = 0x2580;
    private const int LastBlock = 0x259F;

    // For each character, the thickness of the arms that go left, up, right and down: 1 light, 2 heavy, 3 double.
    private static readonly Dictionary<int, (int Left, int Up, int Right, int Down)> Arms = new()
    {
        ['─'] = (1, 0, 1, 0), ['━'] = (2, 0, 2, 0), ['│'] = (0, 1, 0, 1), ['┃'] = (0, 2, 0, 2),
        ['┌'] = (0, 0, 1, 1), ['┐'] = (1, 0, 0, 1), ['└'] = (0, 1, 1, 0), ['┘'] = (1, 1, 0, 0),
        ['╭'] = (0, 0, 1, 1), ['╮'] = (1, 0, 0, 1), ['╰'] = (0, 1, 1, 0), ['╯'] = (1, 1, 0, 0),
        ['├'] = (0, 1, 1, 1), ['┤'] = (1, 1, 0, 1), ['┬'] = (1, 0, 1, 1), ['┴'] = (1, 1, 1, 0), ['┼'] = (1, 1, 1, 1),
        ['┏'] = (0, 0, 2, 2), ['┓'] = (2, 0, 0, 2), ['┗'] = (0, 2, 2, 0), ['┛'] = (2, 2, 0, 0),
        ['┣'] = (0, 2, 2, 2), ['┫'] = (2, 2, 0, 2), ['┳'] = (2, 0, 2, 2), ['┻'] = (2, 2, 2, 0), ['╋'] = (2, 2, 2, 2),
        ['═'] = (3, 0, 3, 0), ['║'] = (0, 3, 0, 3), ['╔'] = (0, 0, 3, 3), ['╗'] = (3, 0, 0, 3), ['╚'] = (0, 3, 3, 0), ['╝'] = (3, 3, 0, 0),
        ['╠'] = (0, 3, 3, 3), ['╣'] = (3, 3, 0, 3), ['╦'] = (3, 0, 3, 3), ['╩'] = (3, 3, 3, 0), ['╬'] = (3, 3, 3, 3),
        ['╴'] = (1, 0, 0, 0), ['╵'] = (0, 1, 0, 0), ['╶'] = (0, 0, 1, 0), ['╷'] = (0, 0, 0, 1)
    };

    public static bool CanPaint(int character) => (character >= FirstLine && Arms.ContainsKey(character)) || character is >= FirstBlock and <= LastBlock;

    public static void Paint(DrawingContext context, int character, Rect cell, Brush brush, double pixelsPerDip)
    {
        if (character >= FirstBlock) PaintBlock(context, character, cell, brush, pixelsPerDip);
        else PaintLines(context, Arms[character], cell, brush, pixelsPerDip);
    }

    private static void PaintLines(DrawingContext context, (int Left, int Up, int Right, int Down) arms, Rect cell, Brush brush, double scale)
    {
        var unit = Math.Max(1, Math.Round(cell.Width * scale / 9)) / scale;
        var isDouble = arms is { Left: 3 } or { Up: 3 } or { Right: 3 } or { Down: 3 };
        double[] offsets = isDouble ? [-1.5 * unit, 0.5 * unit] : [0];
        var x = Snap(cell.X + (cell.Width / 2), scale);
        var y = Snap(cell.Y + (cell.Height / 2), scale);
        var reach = isDouble ? 1.5 * unit : 0;
        foreach (var offset in offsets)
        {
            Horizontal(arms.Left, cell.Left, x + reach + unit, offset);
            Horizontal(arms.Right, x - reach, cell.Right, offset);
            Vertical(arms.Up, cell.Top, y + reach + unit, offset);
            Vertical(arms.Down, y - reach, cell.Bottom, offset);
        }

        void Horizontal(int weight, double from, double to, double offset)
        {
            if (weight == 0) return;
            var thickness = weight == 2 ? unit * 2 : unit;
            context.DrawRectangle(brush, null, new Rect(from, y + offset - (weight == 2 ? unit / 2 : 0), to - from, thickness));
        }

        void Vertical(int weight, double from, double to, double offset)
        {
            if (weight == 0) return;
            var thickness = weight == 2 ? unit * 2 : unit;
            context.DrawRectangle(brush, null, new Rect(x + offset - (weight == 2 ? unit / 2 : 0), from, thickness, to - from));
        }
    }

    private static void PaintBlock(DrawingContext context, int character, Rect cell, Brush brush, double scale)
    {
        switch (character)
        {
            case 0x2580: Fill(0, 0, 1, 0.5); break;
            case >= 0x2581 and <= 0x2588: Fill(0, 1 - ((character - 0x2580) / 8.0), 1, (character - 0x2580) / 8.0); break;
            case >= 0x2589 and <= 0x258F: Fill(0, 0, (0x2590 - character) / 8.0, 1); break;
            case 0x2590: Fill(0.5, 0, 0.5, 1); break;
            case >= 0x2591 and <= 0x2593:
                context.PushOpacity((character - 0x2590) * 0.25);
                Fill(0, 0, 1, 1);
                context.Pop();
                break;
            case 0x2594: Fill(0, 0, 1, 0.125); break;
            case 0x2595: Fill(0.875, 0, 0.125, 1); break;
            default: FillQuarters(character); break;
        }

        // Bits: 1 top left, 2 top right, 4 bottom left, 8 bottom right.
        void FillQuarters(int value)
        {
            int[] quarters = [4, 8, 1, 13, 9, 7, 11, 2, 6, 14];
            var bits = quarters[value - 0x2596];
            if ((bits & 1) != 0) Fill(0, 0, 0.5, 0.5);
            if ((bits & 2) != 0) Fill(0.5, 0, 0.5, 0.5);
            if ((bits & 4) != 0) Fill(0, 0.5, 0.5, 0.5);
            if ((bits & 8) != 0) Fill(0.5, 0.5, 0.5, 0.5);
        }

        void Fill(double left, double top, double width, double height)
        {
            var from = new Point(Snap(cell.X + (left * cell.Width), scale), Snap(cell.Y + (top * cell.Height), scale));
            var to = new Point(Snap(cell.X + ((left + width) * cell.Width), scale), Snap(cell.Y + ((top + height) * cell.Height), scale));
            context.DrawRectangle(brush, null, new Rect(from, to));
        }
    }

    private static double Snap(double value, double scale) => Math.Round(value * scale) / scale;
}
