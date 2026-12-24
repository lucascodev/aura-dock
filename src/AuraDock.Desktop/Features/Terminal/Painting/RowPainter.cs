using System.Globalization;
using System.Windows;
using System.Windows.Media;
using AuraDock.Domain.Terminal.Cells;

namespace AuraDock.Desktop.Features.Terminal.Painting;

internal sealed class RowPainter(TerminalFont font, TerminalPalette palette)
{
    public const double Gutter = 18;
    private const double MarkSize = 6;

    private readonly List<ushort> glyphs = [];
    private readonly List<double> advances = [];

    public void Paint(DrawingContext context, TerminalLine line, RowDecoration decoration)
    {
        PaintBackgrounds(context, line);
        if (decoration.Selection is { } selection) context.DrawRectangle(palette.Selection, null, GetArea(selection.From, selection.To));
        PaintText(context, line, decoration);
        if (decoration.Ghost.Length > 0) PaintGhost(context, line.Width, decoration);
        PaintMark(context, decoration.Mark);
    }

    public Rect GetArea(int from, int to) => new(Gutter + (from * font.CellWidth), 0, Math.Max(0, to - from) * font.CellWidth, font.CellHeight);

    public void PaintCharacter(DrawingContext context, TerminalCell cell, int column, Brush brush)
    {
        if (cell.Character is ' ' or TerminalCell.Continuation) return;
        PaintAlone(context, cell, column, brush);
    }

    private void PaintBackgrounds(DrawingContext context, TerminalLine line)
    {
        for (var column = 0; column < line.Width;)
        {
            var start = column;
            var style = line[column].Style;
            while (column < line.Width && line[column].Style == style) column++;
            if (palette.GetBrushes(style).Background is { } brush) context.DrawRectangle(brush, null, GetArea(start, column));
        }
    }

    // Letters with the same look go together in one drawing, which is much faster than one by one.
    private void PaintText(DrawingContext context, TerminalLine line, RowDecoration decoration)
    {
        for (var column = 0; column < line.Width;)
        {
            var start = column;
            var style = line[column].Style;
            var highlight = decoration.Highlights?[column];
            var brush = highlight is { } kind ? palette.GetHighlight(kind) : palette.GetBrushes(style).Text;
            var face = font.GetFace(style.Effects.HasFlag(CellEffects.Bold), style.Effects.HasFlag(CellEffects.Italic));
            glyphs.Clear();
            advances.Clear();
            var runStart = column;
            for (; column < line.Width && line[column].Style == style && decoration.Highlights?[column] == highlight; column++)
            {
                var cell = line[column];
                if (!cell.IsContinuation && face is not null && !BoxPainter.CanPaint(cell.Character) && face.CharacterToGlyphMap.TryGetValue(cell.Character, out var glyph) && !IsWide(line, column))
                {
                    glyphs.Add(glyph);
                    advances.Add(font.CellWidth);
                    continue;
                }
                PaintRun(context, face, runStart, brush);
                runStart = column + 1;
                PaintCharacter(context, cell, column, brush);
            }
            PaintRun(context, face, runStart, brush);
            PaintLines(context, style, start, column, brush, decoration.Link);
        }
    }

    private void PaintRun(DrawingContext context, GlyphTypeface? face, int column, Brush brush)
    {
        // Spaces draw nothing, so runs made only of them are skipped.
        if (glyphs.Count > 0 && face is not null && HasInk(face))
        {
            var origin = new Point(Gutter + (column * font.CellWidth), font.Baseline);
            context.DrawGlyphRun(brush, new GlyphRun(face, 0, false, font.Size, (float)font.PixelsPerDip, glyphs.ToArray(), origin, advances.ToArray(), null, null, null, null, null, null));
        }
        glyphs.Clear();
        advances.Clear();
    }

    private bool HasInk(GlyphTypeface face) => !face.CharacterToGlyphMap.TryGetValue(' ', out var space) || glyphs.Any(glyph => glyph != space);

    // Emoji and letters that the font does not have come from other fonts of Windows.
    private void PaintAlone(DrawingContext context, TerminalCell cell, int column, Brush brush)
    {
        var area = GetArea(column, column + CharacterWidth.Get(cell.Character));
        if (BoxPainter.CanPaint(cell.Character))
        {
            BoxPainter.Paint(context, cell.Character, area, brush, font.PixelsPerDip);
            return;
        }
        var typeface = font.CreateTypeface(cell.Style.Effects.HasFlag(CellEffects.Bold), cell.Style.Effects.HasFlag(CellEffects.Italic));
        var text = new FormattedText(char.ConvertFromUtf32(cell.Character), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, font.Size, brush, font.PixelsPerDip);
        context.PushClip(new RectangleGeometry(area));
        context.DrawText(text, new Point(area.X + Math.Max(0, (area.Width - text.WidthIncludingTrailingWhitespace) / 2), font.Baseline - text.Baseline));
        context.Pop();
    }

    private void PaintLines(DrawingContext context, CellStyle style, int from, int to, Brush brush, (int From, int To)? link)
    {
        var thickness = Math.Max(1, Math.Round(font.Size * font.PixelsPerDip / 14)) / font.PixelsPerDip;
        var below = Math.Min(font.CellHeight - thickness, font.Baseline + (2 * thickness));
        if (style.Effects.HasFlag(CellEffects.Underline)) Draw(from, to, below);
        if (style.Effects.HasFlag(CellEffects.Strikethrough)) Draw(from, to, font.Baseline - Math.Round(font.Size * 0.3));
        if (link is { } area) Draw(Math.Max(from, area.From), Math.Min(to, area.To), below);

        void Draw(int first, int last, double top)
        {
            if (last <= first) return;
            var columns = GetArea(first, last);
            context.DrawRectangle(brush, null, new Rect(columns.X, top, columns.Width, thickness));
        }
    }

    private void PaintGhost(DrawingContext context, int width, RowDecoration decoration)
    {
        var available = width - decoration.GhostColumn;
        var text = decoration.Ghost.Length <= available ? decoration.Ghost : decoration.Ghost[..Math.Max(0, available - 1)] + "…";
        for (var i = 0; i < text.Length; i++) PaintCharacter(context, new TerminalCell(text[i], CellStyle.Default), decoration.GhostColumn + i, palette.Ghost);
    }

    private void PaintMark(DrawingContext context, CommandMark mark)
    {
        var brush = mark switch
        {
            CommandMark.Running => palette.Running,
            CommandMark.Succeeded => palette.Succeeded,
            CommandMark.Failed => palette.Failed,
            CommandMark.Unknown => palette.Ghost,
            _ => null
        };
        if (brush is not null) context.DrawEllipse(brush, null, new Point(Gutter / 2, font.CellHeight / 2), MarkSize / 2, MarkSize / 2);
    }

    private static bool IsWide(TerminalLine line, int column) => column + 1 < line.Width && line[column + 1].IsContinuation;
}
