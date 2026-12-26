# 0009. Extract .7z, .rar and .tar with the library of Windows

Date: 2026-12-25. Status: accepted.

## Context

.NET only opens `.zip`. People receive `.7z` and `.rar` files too, and the project does not use third-party packages. Windows 11 opens these formats in the Explorer since an update of the end of 2023, so what it takes is already in the computer.

## Decision

1. `ArchiveReader` uses `archiveint.dll`, the libarchive that comes with Windows, loaded only from the system folder.
2. Before offering **Extract here**, `ArchiveSupport` checks that the library is there and knows the formats. Without it, only `.zip` is offered.
3. Only the formats of the menu are turned on: `.7z`, `.rar` and `.tar`, alone or with gzip, bzip2, xz or zstd.
4. Aura Dock writes the files, not the library. Each name goes through `ArchivedPath`, so nothing leaves the new folder. Links are left out.
5. Everything is extracted, or nothing. The size of each file is compared, because the library does not complain about a part that is missing.
6. `.zip` stays with .NET.

## Alternatives

- **`tar.exe`**: comes with Windows and is documented, but skips files whose names have letters outside of the language of the computer, such as Japanese or emoji.
- **The folders of the Explorer**: depend on no other program having taken the format, and open their own windows.
- **A package such as SharpCompress**: would be the first one of others in the app.

## Consequences

- Files with a password are not extracted, because the library does not open them.
- The library belongs to Windows and is not documented for other programs. If it changes, the option disappears instead of failing.
- Its corrections of security arrive with Windows Update. It runs inside Aura Dock, so a serious error in it would close the dock.
