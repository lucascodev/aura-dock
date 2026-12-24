namespace AuraDock.UseCases.Computer.Sound;

public interface IAudioDevices
{
    IReadOnlyList<AudioDevice> GetAll(AudioFlow flow);
    void SetDefault(AudioDevice device);
    double? GetMicrophoneLevel();
    void SetMicrophoneLevel(double level);
}
