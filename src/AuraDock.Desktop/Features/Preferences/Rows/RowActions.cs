namespace AuraDock.Desktop.Features.Preferences.Rows;

internal static class RowActions
{
    public static Task Run(Action action)
    {
        action();
        return Task.CompletedTask;
    }

    public static Task ChangeAsync(Action change, Action refresh) => ChangeAsync(() => Task.Run(change), refresh);

    public static async Task ChangeAsync(Func<Task> change, Action refresh)
    {
        await change();
        refresh();
    }
}
