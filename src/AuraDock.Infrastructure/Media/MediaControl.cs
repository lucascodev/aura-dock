using System.Runtime.InteropServices;
using AuraDock.UseCases.Media;
using Windows.Media.Control;

namespace AuraDock.Infrastructure.Media;

public sealed class MediaControl : IMediaControl
{
    public async Task<MediaTrack?> GetTrackAsync()
    {
        try
        {
            var session = await GetSessionAsync();
            if (session is null) return null;
            var properties = await session.TryGetMediaPropertiesAsync();
            if (properties is null || string.IsNullOrWhiteSpace(properties.Title)) return null;
            var isPlaying = session.GetPlaybackInfo().PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing;
            return new MediaTrack(properties.Title, properties.Artist ?? "", isPlaying);
        }
        catch (Exception exception) when (exception is COMException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    public async Task<byte[]?> GetCoverAsync()
    {
        try
        {
            if (await GetSessionAsync() is not { } session) return null;
            var properties = await session.TryGetMediaPropertiesAsync();
            if (properties?.Thumbnail is not { } thumbnail) return null;
            using var source = await thumbnail.OpenReadAsync();
            await using var stream = source.AsStreamForRead();
            using var copy = new MemoryStream();
            await stream.CopyToAsync(copy);
            return copy.ToArray();
        }
        catch (Exception exception) when (exception is COMException or UnauthorizedAccessException or IOException)
        {
            return null;
        }
    }

    public Task TogglePlaybackAsync() => RunAsync(async session => await session.TryTogglePlayPauseAsync());

    public Task SkipNextAsync() => RunAsync(async session => await session.TrySkipNextAsync());

    public Task SkipPreviousAsync() => RunAsync(async session => await session.TrySkipPreviousAsync());

    private static async Task RunAsync(Func<GlobalSystemMediaTransportControlsSession, Task> command)
    {
        try
        {
            if (await GetSessionAsync() is { } session) await command(session);
        }
        catch (Exception exception) when (exception is COMException or UnauthorizedAccessException)
        {
        }
    }

    private static async Task<GlobalSystemMediaTransportControlsSession?> GetSessionAsync()
    {
        var manager = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
        return manager.GetCurrentSession();
    }
}
