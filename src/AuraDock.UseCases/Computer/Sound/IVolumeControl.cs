namespace AuraDock.UseCases.Computer.Sound;

public interface IVolumeControl
{
    double? GetLevel();
    void SetLevel(double level);
    bool IsMuted();
    void SetMuted(bool isMuted);
}
