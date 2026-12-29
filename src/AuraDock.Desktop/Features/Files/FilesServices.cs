using AuraDock.UseCases.Files.Browsing;
using AuraDock.UseCases.Files.Changes;
using AuraDock.UseCases.Files.Details;
using AuraDock.UseCases.Files.Drives;
using AuraDock.UseCases.Files.Renaming;
using AuraDock.UseCases.Files.Tags;
using AuraDock.UseCases.Files.Templates;
using AuraDock.UseCases.Files.Transfer;

namespace AuraDock.Desktop.Features.Files;

internal sealed record FilesServices(IFileSystem Files, IFileTransfer Transfer, IFileTools Tools, IDriveTools Drives, IDiskSpace DiskSpace, ChangeFiles Changes, RenameFiles Renaming, FileHistory History, IFolderViewRepository FolderView, FileTags Tags, ITemplateFolder Templates, INetworkConnections Network);
