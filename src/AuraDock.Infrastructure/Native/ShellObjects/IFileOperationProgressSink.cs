using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.ShellObjects;

[ComImport, Guid("04b0f1a7-9490-44bc-96e1-4296a31252e2"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IFileOperationProgressSink
{
    [PreserveSig] int StartOperations();
    [PreserveSig] int FinishOperations(int result);
    [PreserveSig] int PreRenameItem(uint flags, IShellItem item, nint name);
    [PreserveSig] int PostRenameItem(uint flags, IShellItem item, nint name, int result, IShellItem? created);
    [PreserveSig] int PreMoveItem(uint flags, IShellItem item, IShellItem destination, nint name);
    [PreserveSig] int PostMoveItem(uint flags, IShellItem item, IShellItem destination, nint name, int result, IShellItem? created);
    [PreserveSig] int PreCopyItem(uint flags, IShellItem item, IShellItem destination, nint name);
    [PreserveSig] int PostCopyItem(uint flags, IShellItem item, IShellItem destination, nint name, int result, IShellItem? created);
    [PreserveSig] int PreDeleteItem(uint flags, IShellItem item);
    [PreserveSig] int PostDeleteItem(uint flags, IShellItem item, int result, IShellItem? created);
    [PreserveSig] int PreNewItem(uint flags, IShellItem destination, nint name);
    [PreserveSig] int PostNewItem(uint flags, IShellItem destination, nint name, nint template, uint attributes, int result, IShellItem? created);
    [PreserveSig] int UpdateProgress(uint total, uint done);
    [PreserveSig] int ResetTimer();
    [PreserveSig] int PauseTimer();
    [PreserveSig] int ResumeTimer();
}
