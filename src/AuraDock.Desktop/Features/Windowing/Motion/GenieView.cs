using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using AuraDock.Domain.Windowing.Motion;
using AuraDock.UseCases.Windowing.Previews;

namespace AuraDock.Desktop.Features.Windowing.Motion;

// Draws the picture of a window over a surface that bends. The video card does the work and smooths the edges.
internal sealed class GenieView : Viewport3D
{
    private const int Columns = 16;
    private const double CameraDistance = 10;

    private readonly MeshGeometry3D mesh = new();
    private readonly GeometryModel3D model = new();
    private readonly ModelVisual3D visual = new();
    private readonly double stageWidth;
    private readonly double stageHeight;
    private double marginX;
    private double marginY;

    // The camera counts in pixels of the screen, with its origin at the center.
    public GenieView(double stageWidth, double stageHeight)
    {
        this.stageWidth = stageWidth;
        this.stageHeight = stageHeight;
        IsHitTestVisible = false;
        Camera = new OrthographicCamera(new Point3D(0, 0, CameraDistance), new Vector3D(0, 0, -1), new Vector3D(0, 1, 0), stageWidth);
        model.Geometry = mesh;
        // Plain white light on every side keeps the original colors.
        visual.Content = new Model3DGroup { Children = { new AmbientLight(Colors.White), model } };
    }

    public void Open(WindowPicture picture, IReadOnlyList<GenieRow> rows)
    {
        var bitmap = BitmapSource.Create(picture.Width, picture.Height, 96, 96, PixelFormats.Pbgra32, null, picture.Pixels, picture.Width * 4);
        bitmap.Freeze();
        var brush = new ImageBrush(bitmap) { ViewportUnits = BrushMappingMode.Absolute, Viewport = new Rect(0, 0, 1, 1), Stretch = Stretch.Fill };
        RenderOptions.SetBitmapScalingMode(brush, BitmapScalingMode.HighQuality);
        brush.Freeze();
        var material = new DiffuseMaterial(brush);
        material.Freeze();
        model.Material = material;
        model.BackMaterial = material;
        marginX = WindowPicture.Margin / (double)(picture.Width - (2 * WindowPicture.Margin));
        marginY = WindowPicture.Margin / (double)(picture.Height - (2 * WindowPicture.Margin));

        mesh.TextureCoordinates = CreateTexturePoints(rows.Count);
        mesh.TriangleIndices = CreateTriangles(rows.Count);
        Move(rows, 1);
        if (Children.Count == 0) Children.Add(visual);
    }

    public void Move(IReadOnlyList<GenieRow> rows, double opacity)
    {
        Opacity = opacity;
        var points = new Point3DCollection((rows.Count + 2) * (Columns + 1));
        AddRow(points, Extend(rows[0], rows[1]));
        foreach (var row in rows) AddRow(points, row);
        AddRow(points, Extend(rows[^1], rows[^2]));
        points.Freeze();
        mesh.Positions = points;
    }

    public void Clear()
    {
        Children.Clear();
        model.Material = null;
        model.BackMaterial = null;
    }

    private void AddRow(Point3DCollection points, GenieRow row)
    {
        var margin = (row.Right - row.Left) * marginX;
        var left = row.Left - margin;
        var width = row.Right + margin - left;
        for (var column = 0; column <= Columns; column++)
        {
            points.Add(new Point3D(left + (width * column / Columns) - (stageWidth / 2), (stageHeight / 2) - row.Y, 0));
        }
    }

    // The transparent margin continues the slope of the closest rows.
    private GenieRow Extend(GenieRow edge, GenieRow inner)
    {
        var amount = marginY / Math.Abs(inner.Source - edge.Source);
        return new GenieRow(
            edge.Source,
            edge.Left + ((edge.Left - inner.Left) * amount),
            edge.Right + ((edge.Right - inner.Right) * amount),
            edge.Y + ((edge.Y - inner.Y) * amount));
    }

    private PointCollection CreateTexturePoints(int rowCount)
    {
        var points = new PointCollection((rowCount + 2) * (Columns + 1));
        for (var row = -1; row <= rowCount; row++)
        {
            var content = Math.Clamp(row / (double)(rowCount - 1), 0, 1);
            var y = row < 0 ? 0 : row == rowCount ? 1 : (content + marginY) / (1 + (2 * marginY));
            for (var column = 0; column <= Columns; column++) points.Add(new Point(column / (double)Columns, y));
        }
        points.Freeze();
        return points;
    }

    private static Int32Collection CreateTriangles(int rowCount)
    {
        var indices = new Int32Collection((rowCount + 1) * Columns * 6);
        for (var row = 0; row <= rowCount; row++)
        {
            for (var column = 0; column < Columns; column++)
            {
                var topLeft = (row * (Columns + 1)) + column;
                var bottomLeft = topLeft + Columns + 1;
                foreach (var index in new[] { topLeft, bottomLeft, topLeft + 1, topLeft + 1, bottomLeft, bottomLeft + 1 }) indices.Add(index);
            }
        }
        indices.Freeze();
        return indices;
    }
}
