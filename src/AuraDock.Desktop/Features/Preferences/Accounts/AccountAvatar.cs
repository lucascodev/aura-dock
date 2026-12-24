using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace AuraDock.Desktop.Features.Preferences.Accounts;

internal sealed class AccountAvatar : Border
{
    private const int Sharpness = 2;
    private readonly double size;

    public AccountAvatar(double size)
    {
        this.size = size;
        Width = size;
        Height = size;
        CornerRadius = new CornerRadius(size / 2);
        VerticalAlignment = VerticalAlignment.Center;
        Show(Environment.UserName, "");
    }

    public void Show(string name, string photo)
    {
        if (photo.Length > 0 && Load(photo) is { } image)
        {
            Child = null;
            Background = new ImageBrush(image) { Stretch = Stretch.UniformToFill };
            return;
        }
        SetResourceReference(BackgroundProperty, "Accent");
        Child = new TextBlock
        {
            Text = name.Length > 0 ? name[..1].ToUpperInvariant() : "?",
            FontSize = size * 0.45,
            FontWeight = FontWeights.SemiBold,
            Foreground = Brushes.White,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
    }

    // Read from memory, because the file may be replaced while it is on screen.
    private BitmapImage? Load(string path)
    {
        try
        {
            using var stream = new MemoryStream(File.ReadAllBytes(path));
            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.DecodePixelWidth = (int)size * Sharpness;
            image.StreamSource = stream;
            image.EndInit();
            image.Freeze();
            return image;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or NotSupportedException or FormatException)
        {
            return null;
        }
    }
}
