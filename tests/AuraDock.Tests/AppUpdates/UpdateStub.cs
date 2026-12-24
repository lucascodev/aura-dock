using AuraDock.Domain.AppUpdates;
using AuraDock.UseCases.AppUpdates;
using AuraDock.UseCases.Common.Reliability;

namespace AuraDock.Tests.AppUpdates;

internal sealed class UpdateStub : IReleaseSource, IUpdateNoticeRepository, IActivityLog
{
    public string? Latest { get; set; }
    public bool IsOffline { get; set; }
    public int SearchCount { get; private set; }
    public UpdateNoticeSettings Saved { get; private set; } = new();
    public List<string> Messages { get; } = [];

    public Task<AppRelease?> GetLatestAsync()
    {
        SearchCount++;
        if (IsOffline) throw new UpdateFailedException("offline");
        return Task.FromResult(Latest is null ? null : new AppRelease(ReleaseVersion.Parse(Latest)!, null));
    }

    public UpdateNoticeSettings Load() => Saved;

    public void Save(UpdateNoticeSettings settings) => Saved = settings;

    public void Log(string message) => Messages.Add(message);
}
