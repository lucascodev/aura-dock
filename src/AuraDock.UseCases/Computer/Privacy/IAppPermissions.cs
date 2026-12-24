namespace AuraDock.UseCases.Computer.Privacy;

public interface IAppPermissions
{
    // False when an administrator turned it off for everyone.
    bool CanChange(AppCapability capability);
    bool IsAllowed(AppCapability capability);
    void Allow(AppCapability capability, bool isAllowed);
    // Programs that did not come from the Store share a single permission.
    bool AreProgramsAllowed(AppCapability capability);
    void AllowPrograms(AppCapability capability, bool isAllowed);
    IReadOnlyList<AppPermission> GetApps(AppCapability capability);
    bool IsAllowed(AppCapability capability, string app);
    void Allow(AppCapability capability, string app, bool isAllowed);
    IReadOnlyList<RecentUse> GetRecentPrograms(AppCapability capability);
}
