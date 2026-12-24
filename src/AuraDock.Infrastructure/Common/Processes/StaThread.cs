namespace AuraDock.Infrastructure.Common.Processes;

// Shell objects and network dialogs require a single-threaded apartment.
internal static class StaThread
{
    public static Task RunAsync(Action action, bool keepsProgramOpen = false) => RunAsync(() =>
    {
        action();
        return true;
    }, keepsProgramOpen);

    public static Task<T> RunAsync<T>(Func<T> function, bool keepsProgramOpen = false)
    {
        var completion = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                completion.SetResult(function());
            }
            catch (Exception exception)
            {
                completion.SetException(exception);
            }
        }) { IsBackground = !keepsProgramOpen, Name = "Shell worker" };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return completion.Task;
    }
}
