namespace AuraDock.UseCases.Media;

public interface IMediaControl
{
    Task<MediaTrack?> GetTrackAsync();
    Task<byte[]?> GetCoverAsync();
    Task TogglePlaybackAsync();
    Task SkipNextAsync();
    Task SkipPreviousAsync();
}
