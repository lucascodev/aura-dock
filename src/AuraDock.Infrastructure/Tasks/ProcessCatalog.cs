using System.ComponentModel;
using System.Diagnostics;
using AuraDock.Infrastructure.Windowing.Catalog;
using AuraDock.UseCases.Launcher;
using AuraDock.UseCases.Tasks;
using AuraDock.UseCases.Windowing;

namespace AuraDock.Infrastructure.Tasks;

public sealed class ProcessCatalog(IWindowCatalog windows, IAppTitleResolver titles) : IProcessCatalog
{
    private Dictionary<int, (string Name, string Path)> knownPaths = [];

    public IReadOnlyList<ProcessSample> GetSamples()
    {
        var withWindows = windows.GetOpenWindows().Select(window => window.ProcessName).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var samples = new List<ProcessSample>();
        var paths = new Dictionary<int, (string, string)>();

        foreach (var process in Process.GetProcesses())
        {
            using (process)
            {
                try
                {
                    if (process.Id == 0) continue;
                    var name = process.ProcessName;
                    var path = GetPath(process.Id, name);
                    paths[process.Id] = (name, path);
                    var title = path.Length > 0 ? titles.Resolve(path) : name;
                    samples.Add(new ProcessSample(process.Id, name, title, path, GetProcessorTime(process), process.WorkingSet64, withWindows.Contains(name)));
                }
                catch (InvalidOperationException)
                {
                    // The process ended while the list was being read.
                }
            }
        }
        knownPaths = paths;
        return samples;
    }

    public void End(int processId)
    {
        try
        {
            using var process = Process.GetProcessById(processId);
            process.Kill();
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
        }
        catch (Win32Exception exception)
        {
            throw new UnauthorizedAccessException("O Windows não permitiu encerrar este processo. Ele pode estar aberto como administrador.", exception);
        }
    }

    private string GetPath(int id, string name) =>
        knownPaths.TryGetValue(id, out var known) && known.Name == name ? known.Path : ProcessPath.Get((uint)id);

    private static TimeSpan? GetProcessorTime(Process process)
    {
        try
        {
            return process.TotalProcessorTime;
        }
        catch (Exception exception) when (exception is Win32Exception or InvalidOperationException)
        {
            return null;
        }
    }
}
