using AuraDock.Domain.Files;

namespace AuraDock.UseCases.Files.Browsing;

public sealed record FolderContent(IReadOnlyList<FileItem> Items, string? Error, bool NeedsSignIn = false);
