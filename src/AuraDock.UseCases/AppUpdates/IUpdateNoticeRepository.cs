namespace AuraDock.UseCases.AppUpdates;

public interface IUpdateNoticeRepository
{
    UpdateNoticeSettings Load();
    void Save(UpdateNoticeSettings settings);
}
