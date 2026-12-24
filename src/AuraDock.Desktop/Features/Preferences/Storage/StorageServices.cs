using AuraDock.UseCases.Computer.Switches;
using AuraDock.UseCases.Files.Locations;
using AuraDock.UseCases.Files.Transfer;
using AuraDock.UseCases.Files.Trash;
using AuraDock.UseCases.Storage.Analysis;
using AuraDock.UseCases.Storage.Cleaning;

namespace AuraDock.Desktop.Features.Preferences.Storage;

internal sealed record StorageServices(
    IStorageAnalyzer Analyzer,
    ICleanup Cleanup,
    IProjectLeftovers Leftovers,
    IDuplicateFinder Duplicates,
    ITrash Trash,
    IWindowsNumbers Schedule,
    IPersonalFolders Folders,
    IFileTransfer Transfer);
