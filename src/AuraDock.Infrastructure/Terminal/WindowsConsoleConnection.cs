using System.Collections.Concurrent;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native.Processes;
using AuraDock.UseCases.Terminal.Sessions;
using AuraDock.UseCases.Terminal.Shells;
using Microsoft.Win32.SafeHandles;

namespace AuraDock.Infrastructure.Terminal;

// Runs a shell in a console without a window, which Windows offers to terminal apps.
public sealed class WindowsConsoleConnection(ShellLaunch launch, int columns, int rows) : ITerminalConnection
{
    private const int BufferLength = 32768;
    private static readonly UTF8Encoding Encoding = new(false);

    private readonly BlockingCollection<string> outgoing = [];
    private readonly Lock consoleLock = new();
    private nint console;
    private int exitCode;

    public event Action<string>? Received;
    public event Action<int>? Exited;

    public void Start()
    {
        if (!ConsoleApi.CreatePipe(out var inputRead, out var inputWrite, 0, 0)) throw new Win32Exception();
        if (!ConsoleApi.CreatePipe(out var outputRead, out var outputWrite, 0, 0)) throw new Win32Exception();
        using (inputRead)
        using (outputWrite)
        {
            Marshal.ThrowExceptionForHR(ConsoleApi.CreatePseudoConsole(CreateSize(columns, rows), inputRead, outputWrite, 0, out console));
        }

        ProcessInformation process;
        try
        {
            process = CreateProcess();
        }
        catch (Win32Exception)
        {
            CloseConsole();
            inputWrite.Dispose();
            outputRead.Dispose();
            throw;
        }
        StartThread("Terminal output", () => Read(outputRead));
        StartThread("Terminal input", () => Write(inputWrite));
        StartThread("Terminal process", () => WaitForExit(process));
    }

    public void Send(string text)
    {
        if (!outgoing.IsAddingCompleted) outgoing.Add(text);
    }

    public void Resize(int newColumns, int newRows)
    {
        lock (consoleLock)
        {
            if (console != 0) _ = ConsoleApi.ResizePseudoConsole(console, CreateSize(newColumns, newRows));
        }
    }

    // Closing the console ends the programs in it, and may take a moment while they say goodbye.
    public void Dispose()
    {
        outgoing.CompleteAdding();
        Task.Run(CloseConsole);
    }

    private ProcessInformation CreateProcess()
    {
        nint size = 0;
        ConsoleApi.InitializeProcThreadAttributeList(0, 1, 0, ref size);
        var attributes = Marshal.AllocHGlobal(size);
        var environment = Marshal.StringToHGlobalUni(EnvironmentBlock.Create(launch.Environment));
        try
        {
            if (!ConsoleApi.InitializeProcThreadAttributeList(attributes, 1, 0, ref size)) throw new Win32Exception();
            if (!ConsoleApi.UpdateProcThreadAttribute(attributes, 0, ConsoleApi.PseudoConsoleAttribute, console, nint.Size, 0, 0)) throw new Win32Exception();
            // The empty handles keep the shell from writing to the place where Aura Dock itself was started.
            var startup = new ExtendedStartupInfo { Length = Marshal.SizeOf<ExtendedStartupInfo>(), Attributes = attributes, Flags = ConsoleApi.UsesStandardHandles };
            var isCreated = ConsoleApi.CreateProcessW(null, new StringBuilder(launch.CommandLine), 0, 0, false, ConsoleApi.ExtendedStartup | ConsoleApi.UnicodeEnvironment, environment, launch.Folder, ref startup, out var process);
            var error = Marshal.GetLastPInvokeError();
            ConsoleApi.DeleteProcThreadAttributeList(attributes);
            return isCreated ? process : throw new Win32Exception(error);
        }
        finally
        {
            Marshal.FreeHGlobal(attributes);
            Marshal.FreeHGlobal(environment);
        }
    }

    private void Read(SafeFileHandle handle)
    {
        using var stream = new FileStream(handle, FileAccess.Read, 1);
        var decoder = Encoding.GetDecoder();
        var bytes = new byte[BufferLength];
        var characters = new char[Encoding.GetMaxCharCount(BufferLength)];
        try
        {
            int count;
            while ((count = stream.Read(bytes)) > 0)
            {
                var length = decoder.GetChars(bytes, 0, count, characters, 0);
                if (length > 0) Received?.Invoke(new string(characters, 0, length));
            }
        }
        catch (IOException)
        {
            // The pipe breaks when the console closes, which is the normal end.
        }
        Exited?.Invoke(exitCode);
    }

    private void Write(SafeFileHandle handle)
    {
        using var stream = new FileStream(handle, FileAccess.Write, 1);
        try
        {
            foreach (var text in outgoing.GetConsumingEnumerable())
            {
                stream.Write(Encoding.GetBytes(text));
                stream.Flush();
            }
        }
        catch (IOException)
        {
            // The shell ended with text still on its way.
        }
    }

    // The output only ends after the console closes, so everything the shell wrote is read before the end is announced.
    private void WaitForExit(ProcessInformation process)
    {
        _ = ConsoleApi.WaitForSingleObject(process.Process, ConsoleApi.Forever);
        ConsoleApi.GetExitCodeProcess(process.Process, out exitCode);
        Kernel32.CloseHandle(process.Thread);
        Kernel32.CloseHandle(process.Process);
        CloseConsole();
    }

    private void CloseConsole()
    {
        nint closing;
        lock (consoleLock)
        {
            closing = console;
            console = 0;
        }
        if (closing != 0) ConsoleApi.ClosePseudoConsole(closing);
    }

    private static ConsoleSize CreateSize(int columns, int rows) => new() { Columns = (short)columns, Rows = (short)rows };

    private static void StartThread(string name, ThreadStart run) => new Thread(run) { IsBackground = true, Name = name }.Start();
}
