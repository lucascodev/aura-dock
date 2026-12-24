using System.Diagnostics;
using System.Security.Cryptography;
using AuraDock.Domain.Files.Places;
using AuraDock.Infrastructure.Common.Processes;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Files.Details;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Files.Details;

public sealed class FileTools : IFileTools
{
    private const uint FilePathObject = 2;
    // The content of these files is in the cloud, and reading them would download it.
    private const FileAttributes RecallOnOpen = (FileAttributes)0x40000;
    private const FileAttributes RecallOnRead = (FileAttributes)0x400000;
    private const FileAttributes OnlineOnly = FileAttributes.Offline | RecallOnOpen | RecallOnRead;
    private static readonly string Terminal = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Microsoft\WindowsApps\wt.exe");
    private readonly string codeEditor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Programs\Microsoft VS Code\Code.exe");

    public bool HasCodeEditor => File.Exists(codeEditor);

    public void OpenWith(string path) => SystemProgram.Open("rundll32.exe", $"shell32.dll,OpenAs_RunDLL {path}");

    public void OpenElevated(string path) => Start(path, "", true);

    public void OpenTerminal(string folder, bool isElevated = false)
    {
        if (LocationPath.IsLinux(folder))
        {
            var (distribution, path) = LocationPath.ToLinux(folder);
            StartTerminal(isElevated, "wsl.exe", "-d", distribution, "--cd", path);
            return;
        }
        StartTerminal(isElevated, "-d", $@"{folder.TrimEnd('\\')}\.");
    }

    // Folders of a distribution open through the WSL extension, so terminal and tools run inside Linux.
    public void OpenCodeEditor(string path, bool isFolder)
    {
        if (LocationPath.IsLinux(path))
        {
            var (distribution, linuxPath) = LocationPath.ToLinux(path);
            var address = $"vscode-remote://wsl+{distribution}{Uri.EscapeDataString(linuxPath).Replace("%2F", "/")}";
            Start(codeEditor, $"{(isFolder ? "--folder-uri" : "--file-uri")} \"{address}\"");
            return;
        }
        Start(codeEditor, $"\"{path.TrimEnd('\\')}\"");
    }

    public void ShowProperties(string path)
    {
        if (!Shell32.SHObjectProperties(0, FilePathObject, path, null)) throw new IOException(T("Windows did not open the properties of this item."));
    }

    public void Eject(string drive)
    {
        const int computerFolder = 0x11;
        dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application")!)!;
        shell.NameSpace(computerFolder).ParseName(drive).InvokeVerb("Eject");
    }

    public async Task<string> ComputeHashAsync(string path)
    {
        await using var stream = File.OpenRead(path);
        return Convert.ToHexString(await SHA256.HashDataAsync(stream));
    }

    // Returns null for binary files, which contain null characters.
    public async Task<string?> ReadTextAsync(string path, int maximumLength)
    {
        await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, 4096, true);
        using var reader = new StreamReader(stream);
        var buffer = new char[maximumLength];
        var length = await reader.ReadBlockAsync(buffer);
        return Array.IndexOf(buffer, '\0', 0, length) >= 0 ? null : new string(buffer, 0, length);
    }

    public FileDetails GetDetails(string path)
    {
        var isFolder = Directory.Exists(path);
        FileSystemInfo info = isFolder ? new DirectoryInfo(path) : new FileInfo(path);
        return new FileDetails(
            info.Name,
            isFolder ? T("Folder") : GetKind(info.Extension),
            Path.GetDirectoryName(path) ?? path,
            info.CreationTime,
            info.LastWriteTime,
            isFolder,
            info.Attributes.HasFlag(FileAttributes.ReadOnly) && !isFolder,
            (info.Attributes & OnlineOnly) != 0);
    }

    public Task<FolderSize> MeasureAsync(string path, CancellationToken cancellation) => Task.Run(() =>
    {
        if (File.Exists(path)) return new FolderSize(new FileInfo(path).Length, 1, 0);
        long bytes = 0;
        var files = 0;
        var folders = 0;
        var options = new EnumerationOptions { IgnoreInaccessible = true, RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint };
        foreach (var item in new DirectoryInfo(path).EnumerateFileSystemInfos("*", options))
        {
            cancellation.ThrowIfCancellationRequested();
            if (item is FileInfo file)
            {
                bytes += file.Length;
                files++;
            }
            else
            {
                folders++;
            }
        }
        return new FolderSize(bytes, files, folders);
    }, cancellation);

    private static string GetKind(string extension)
    {
        using var key = Registry.ClassesRoot.OpenSubKey(extension);
        var type = key?.GetValue(null)?.ToString();
        if (!string.IsNullOrEmpty(type))
        {
            using var typeKey = Registry.ClassesRoot.OpenSubKey(type);
            if (typeKey?.GetValue(null)?.ToString() is { Length: > 0 } description) return description;
        }
        return extension.Length > 1 ? T($"{extension[1..].ToUpperInvariant()} file") : T("File");
    }

    // For this program a semicolon begins another command, and the name of a folder may have one.
    private static void StartTerminal(bool isElevated, params string[] arguments)
    {
        var start = new ProcessStartInfo(Terminal) { UseShellExecute = true, Verb = isElevated ? "runas" : "" };
        foreach (var argument in arguments) start.ArgumentList.Add(argument.Replace(";", @"\;"));
        Process.Start(start)?.Dispose();
    }

    private static void Start(string target, string arguments, bool isElevated = false) =>
        Process.Start(new ProcessStartInfo(target, arguments) { UseShellExecute = true, Verb = isElevated ? "runas" : "" })?.Dispose();
}
