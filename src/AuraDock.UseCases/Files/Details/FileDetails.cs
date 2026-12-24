namespace AuraDock.UseCases.Files.Details;

public sealed record FileDetails(string Name, string Kind, string Folder, DateTime CreatedAt, DateTime ModifiedAt, bool IsFolder, bool IsReadOnly, bool IsOnlineOnly);
