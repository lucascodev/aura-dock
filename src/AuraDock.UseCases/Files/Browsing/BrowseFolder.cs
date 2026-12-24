using System.Runtime.InteropServices;
using System.Security;
using AuraDock.Domain.Files.Places;

namespace AuraDock.UseCases.Files.Browsing;

public sealed class BrowseFolder(IFileSystem files)
{
    // Servers and Linux distributions can take seconds to answer, so this never runs on the caller's thread.
    public Task<FolderContent> ExecuteAsync(string path, bool includeHidden) => Task.Run(() => Execute(path, includeHidden));

    public FolderContent Execute(string path, bool includeHidden)
    {
        try
        {
            var items = FileSorter.Sort(files.List(path, includeHidden), FileSort.Name);
            var isEmptyNetwork = path == LocationPath.Network && items.Count == 0;
            return new FolderContent(items, isEmptyNetwork ? "Nenhum computador encontrado na rede.\nUse Conectar a servidor, no botão de rede acima, ou ative a descoberta de rede no Windows." : null);
        }
        catch (UnauthorizedAccessException)
        {
            return LocationPath.IsRemote(path)
                ? new FolderContent([], "Este local pede usuário e senha.", true)
                : new FolderContent([], "Você não tem permissão para abrir esta pasta.");
        }
        catch (IOException)
        {
            var isRemote = LocationPath.IsRemote(path);
            return new FolderContent([], isRemote ? "Não foi possível acessar este local da rede." : "Não foi possível abrir esta pasta. Ela pode ter sido movida ou apagada.", isRemote);
        }
        catch (Exception exception) when (exception is ExternalException or ArgumentException or NotSupportedException or SecurityException or InvalidOperationException)
        {
            return new FolderContent([], "O Windows não conseguiu listar este local.");
        }
    }
}
