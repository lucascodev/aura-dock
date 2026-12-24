using AuraDock.UseCases.Files.Browsing;
using AuraDock.UseCases.Files.Details;
using AuraDock.UseCases.Files.Renaming;
using AuraDock.UseCases.Files.Transfer;
using AuraDock.UseCases.Files.Trash;

namespace AuraDock.Desktop.Features.Files;

internal sealed record FilesServices(IFileSystem Files, IFileTransfer Transfer, IFileTools Tools, ITrash Trash, RenameFiles Renaming, INetworkConnections Network);
