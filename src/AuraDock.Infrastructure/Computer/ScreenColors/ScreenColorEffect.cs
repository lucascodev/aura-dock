using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Display;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Computer.ScreenColors;

namespace AuraDock.Infrastructure.Computer.ScreenColors;

// Windows ties the effect to the thread that asked for it and removes it when the app closes.
public sealed class ScreenColorEffect(Action<string> log) : IScreenColorEffect, IDisposable
{
    private readonly BlockingCollection<(float[]? Matrix, TaskCompletionSource<bool> Result)> requests = [];
    private readonly Lock starting = new();
    private Thread? thread;

    public bool Apply(float[]? matrix)
    {
        lock (starting)
        {
            // Nothing to remove when nothing was ever applied.
            if (thread is null && matrix is null) return true;
            if (thread is null)
            {
                thread = new Thread(Run) { IsBackground = true, Name = "Screen colors" };
                thread.Start();
            }
        }
        var result = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        requests.Add((matrix, result));
        return result.Task.GetAwaiter().GetResult();
    }

    public void Dispose() => requests.CompleteAdding();

    private void Run()
    {
        var isActive = false;
        foreach (var (matrix, result) in requests.GetConsumingEnumerable())
        {
            if (matrix is null)
            {
                if (isActive) Magnification.MagUninitialize();
                isActive = false;
                result.SetResult(true);
                continue;
            }
            isActive = isActive || Magnification.MagInitialize();
            var effect = new ColorEffect { Matrix = matrix };
            var isApplied = isActive && Magnification.MagSetFullscreenColorEffect(ref effect);
            if (!isApplied) log($"Cores da tela: o Windows recusou a mudança, código {Marshal.GetLastPInvokeError()}");
            result.SetResult(isApplied);
        }
        if (isActive) Magnification.MagUninitialize();
    }
}
