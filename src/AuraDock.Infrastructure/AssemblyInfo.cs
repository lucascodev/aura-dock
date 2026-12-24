using System.Runtime.InteropServices;

// Every library used here comes with Windows. Looking only in its folder keeps a file with the same name next to the app from being loaded.
[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
