using AuraDock.UseCases.Files.Browsing;

namespace AuraDock.Desktop.Features.Files.Browser;

internal sealed record FolderOrder(FileSort Sort, bool IsReversed);
