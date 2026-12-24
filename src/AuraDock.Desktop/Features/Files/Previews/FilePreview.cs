using System.Windows.Media;

namespace AuraDock.Desktop.Features.Files.Previews;

// What can be shown of the content of a file: a picture, the first lines, or nothing.
internal sealed record FilePreview(ImageSource? Image = null, string? Text = null);
