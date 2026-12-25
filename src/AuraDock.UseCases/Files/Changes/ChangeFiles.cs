using System.Globalization;
using AuraDock.UseCases.Files.Browsing;
using AuraDock.UseCases.Files.Renaming;
using AuraDock.UseCases.Files.Transfer;
using AuraDock.UseCases.Files.Trash;

namespace AuraDock.UseCases.Files.Changes;

// What the person does to the files, kept so it can be undone.
public sealed class ChangeFiles(IFileSystem files, IFileTransfer transfer, ITrash trash, FileHistory history)
{
    public void CreateFolder(string parent, string name) => AddNew(files.CreateFolder(parent, name));

    public void CreateTextFile(string parent, string name) => AddNew(files.CreateTextFile(parent, name));

    public void CreateImage(string parent, byte[] png, DateTime now) =>
        AddNew(files.CreateImage(parent, T($"Image {now.ToString("yyyy-MM-dd HH.mm.ss", CultureInfo.InvariantCulture)}"), png));

    public void CreateFromTemplate(string template, string parent) => AddNew(files.CreateFromTemplate(template, parent));

    public void CreateShortcut(string target, string folder) => AddNew(files.CreateShortcut(target, folder));

    public async Task CompressAsync(IReadOnlyList<string> paths, string destination) => AddNew(await transfer.CompressAsync(paths, destination).ConfigureAwait(false));

    public async Task ExtractAsync(string archive, string destination) => AddNew(await transfer.ExtractAsync(archive, destination).ConfigureAwait(false));

    public async Task CopyAsync(IReadOnlyList<string> paths, string destination)
    {
        var result = await transfer.CopyAsync(paths, destination).ConfigureAwait(false);
        Add(ChangeKind.Copy, result, new NewItems(ChangeKind.Copy, result.Items.Select(item => item.To).ToList(), trash));
    }

    public async Task MoveAsync(IReadOnlyList<string> paths, string destination) =>
        AddMoved(ChangeKind.Move, await transfer.MoveAsync(paths, destination).ConfigureAwait(false));

    public async Task MoveToNewFolderAsync(IReadOnlyList<string> paths, string parent, string name)
    {
        var folder = files.CreateFolder(parent, RequiredName.Read(name));
        var result = TransferResult.Nothing;
        try
        {
            result = await transfer.MoveAsync(paths, folder).ConfigureAwait(false);
        }
        finally
        {
            if (result.Items.Count == 0) await GatheredItems.RemoveIfEmptyAsync(folder, files, trash).ConfigureAwait(false);
        }
        Add(ChangeKind.Gather, result, new GatheredItems(folder, new MovedItems(ChangeKind.Move, result.Items, transfer), files, trash));
    }

    public async Task MoveToTrashAsync(IReadOnlyList<string> paths) =>
        AddMoved(ChangeKind.Trash, await trash.MoveToTrashAsync(paths).ConfigureAwait(false));

    private void AddNew(string path) => history.Add(new NewItems(ChangeKind.Create, [path], trash));

    private void AddMoved(ChangeKind kind, TransferResult result) => Add(kind, result, new MovedItems(kind, result.Items, transfer));

    private void Add(ChangeKind kind, TransferResult result, IFileChange change)
    {
        if (result.Items.Count > 0) history.Add(change);
        else if (result.HasLoss) history.Add(new LostChange(kind));
    }
}
