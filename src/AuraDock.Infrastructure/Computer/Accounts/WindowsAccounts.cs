using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Common.Processes;
using AuraDock.Infrastructure.Native.Accounts;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native;
using AuraDock.UseCases.Computer.Accounts;
using Windows.Security.Credentials;

namespace AuraDock.Infrastructure.Computer.Accounts;

public sealed class WindowsAccounts(AccountPhoto photo) : IAccounts
{
    private const int DetailsLevel = 3;
    private const int IdentityLevel = 24;
    private const int NormalAccounts = 2;
    private const int WholeList = -1;
    private const int DomainJoined = 3;
    // Below this number are the accounts that Windows creates for itself.
    private const uint FirstPersonId = 1000;
    private const int SecondsPerDay = 86400;

    public event Action? Changed;

    public async Task<AccountProfile> GetCurrentAsync()
    {
        var hasPin = await HasPinAsync();
        return await Task.Run(() =>
        {
            var name = Environment.UserName;
            var info = ReadDetails(name);
            return new AccountProfile(
                name,
                info.FullName,
                ReadEmail(name),
                info.IsAdministrator,
                photo.Find(),
                photo.HasOwn,
                ReadWorkplace(),
                hasPin,
                info.PasswordDays);
        });
    }

    public IReadOnlyList<OtherAccount> GetOthers()
    {
        var resume = 0;
        if (NetApi32.NetUserEnum(null, DetailsLevel, NormalAccounts, out var buffer, WholeList, out var count, out _, ref resume) != 0) return [];
        try
        {
            var size = Marshal.SizeOf<UserInfo>();
            return Enumerable.Range(0, count)
                .Select(index => Marshal.PtrToStructure<UserInfo>(buffer + index * size))
                .Where(user => user.Id >= FirstPersonId)
                .Select(user => new OtherAccount(
                    NativeText.Read(user.Name),
                    NativeText.Read(user.FullName),
                    user.Privilege == UserInfo.Administrator,
                    (user.Flags & UserInfo.DisabledFlag) == 0,
                    user.LastLogon == 0 ? null : DateTimeOffset.FromUnixTimeSeconds(user.LastLogon).LocalDateTime))
                .Where(user => !user.Name.Equals(Environment.UserName, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        finally
        {
            NetApi32.NetApiBufferFree(buffer);
        }
    }

    public void SetPhoto(string path)
    {
        photo.Set(path);
        Changed?.Invoke();
    }

    public void RemovePhoto()
    {
        photo.Remove();
        Changed?.Invoke();
    }

    public async Task RenameAsync(string fullName)
    {
        if (AccountName.FindFullNameProblem(fullName) is { } problem) throw new InvalidOperationException(problem);
        await RunAsAdministratorAsync($"user \"{Environment.UserName}\" /fullname:\"{fullName}\"");
        Changed?.Invoke();
    }

    // The person chooses the password when signing in for the first time, so it never passes through here.
    public Task AddAsync(string name)
    {
        Check(name);
        return RunAsAdministratorAsync($"user \"{name}\" /add /passwordreq:no /logonpasswordchg:yes");
    }

    public Task SetEnabledAsync(string name, bool isEnabled)
    {
        Check(name);
        return RunAsAdministratorAsync($"user \"{name}\" /active:{(isEnabled ? "yes" : "no")}");
    }

    public Task RemoveAsync(string name)
    {
        Check(name);
        return RunAsAdministratorAsync($"user \"{name}\" /delete");
    }

    private static void Check(string name)
    {
        if (AccountName.FindProblem(name) is { } problem) throw new InvalidOperationException(problem);
        if (name.Equals(Environment.UserName, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException(T("This is the account in use."));
    }

    private static Task RunAsAdministratorAsync(string arguments) => Elevation.RunAsync("net.exe", arguments, T("Windows did not accept the change to this account."));

    private static async Task<bool> HasPinAsync()
    {
        try
        {
            return await KeyCredentialManager.IsSupportedAsync();
        }
        catch (COMException)
        {
            return false;
        }
    }

    private static (string FullName, bool IsAdministrator, int PasswordDays) ReadDetails(string name) => Read<UserInfo, (string, bool, int)>(
        name,
        DetailsLevel,
        info => (NativeText.Read(info.FullName), info.Privilege == UserInfo.Administrator, (int)(info.PasswordSeconds / SecondsPerDay)),
        ("", false, 0));

    private static string ReadEmail(string name) => Read<UserIdentity, string>(name, IdentityLevel, identity => identity.IsInternet != 0 ? NativeText.Read(identity.Principal) : "", "");

    // The texts live in the buffer of Windows, so they are converted before it is released.
    private static TResult Read<TInfo, TResult>(string name, int level, Func<TInfo, TResult> convert, TResult missing) where TInfo : struct
    {
        if (NetApi32.NetUserGetInfo(null, name, level, out var buffer) != 0) return missing;
        try
        {
            return convert(Marshal.PtrToStructure<TInfo>(buffer));
        }
        finally
        {
            NetApi32.NetApiBufferFree(buffer);
        }
    }

    private static string ReadWorkplace()
    {
        if (NetApi32.NetGetJoinInformation(null, out var buffer, out var status) != 0) return "";
        try
        {
            return status == DomainJoined ? NativeText.Read(buffer) : "";
        }
        finally
        {
            NetApi32.NetApiBufferFree(buffer);
        }
    }
}
