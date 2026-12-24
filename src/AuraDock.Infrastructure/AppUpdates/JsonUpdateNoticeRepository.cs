using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Common.Json;
using AuraDock.UseCases.AppUpdates;

namespace AuraDock.Infrastructure.AppUpdates;

public sealed class JsonUpdateNoticeRepository(ConfigurationFolder folder) : IUpdateNoticeRepository
{
    private readonly JsonStore store = new(folder, folder.UpdateNoticeFile);

    public UpdateNoticeSettings Load() => store.Read<UpdateNoticeSettings>() ?? new UpdateNoticeSettings();

    public void Save(UpdateNoticeSettings settings) => store.Write(settings);
}
