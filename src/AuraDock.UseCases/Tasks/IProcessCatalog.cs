namespace AuraDock.UseCases.Tasks;

public interface IProcessCatalog
{
    IReadOnlyList<ProcessSample> GetSamples();
    void End(int processId);
}
