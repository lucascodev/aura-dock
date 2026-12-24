using System.Windows;
using System.Windows.Media;
using AuraDock.Domain.Files.Tags;

namespace AuraDock.Desktop.Features.Files.Tags;

// The tags of one file. Drawn in one element, because a folder may have thousands of files and most have no tag.
internal sealed class TagDots : FrameworkElement
{
    private const double Diameter = 10;
    // Several tags overlap a little, like a pile of them.
    private const double Step = 6;

    public static readonly DependencyProperty TagsProperty = DependencyProperty.Register(
        nameof(Tags), typeof(IReadOnlyList<TagColor>), typeof(TagDots), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

    public IReadOnlyList<TagColor>? Tags
    {
        get => (IReadOnlyList<TagColor>?)GetValue(TagsProperty);
        set => SetValue(TagsProperty, value);
    }

    protected override Size MeasureOverride(Size availableSize) =>
        Tags is { Count: > 0 } tags ? new Size(Diameter + (Step * (tags.Count - 1)), Diameter) : new Size();

    protected override void OnRender(DrawingContext drawing)
    {
        if (Tags is not { } tags) return;
        for (var index = tags.Count - 1; index >= 0; index--)
        {
            var center = new Point((Diameter / 2) + (Step * index), RenderSize.Height / 2);
            drawing.DrawEllipse(TagPalette.GetBrush(tags[index]), null, center, Diameter / 2, Diameter / 2);
        }
    }
}
