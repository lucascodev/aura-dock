using AuraDock.Domain.Files;
using AuraDock.UseCases.Files.Details;

namespace AuraDock.Desktop.Features.Files.Previews;

internal sealed class PreviewReader(IFileTools tools)
{
    public async Task<FilePreview> ReadAsync(FileItem item, int imageWidth, int textLength)
    {
        if (!PreviewTypes.CanRead(item)) return new FilePreview();
        if (PreviewTypes.IsImage(item.FullPath)) return new FilePreview(await ThumbnailLoader.LoadAsync(item.FullPath, imageWidth));
        var text = await tools.ReadTextAsync(item.FullPath, textLength);
        return new FilePreview(Text: string.IsNullOrWhiteSpace(text) ? null : text);
    }
}
