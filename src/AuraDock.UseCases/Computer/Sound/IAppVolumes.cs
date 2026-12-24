namespace AuraDock.UseCases.Computer.Sound;

public interface IAppVolumes
{
    IReadOnlyList<AppVolume> GetAll();
    void SetLevel(string processPath, double level);
}
