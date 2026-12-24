# Contributing

[Português](CONTRIBUTING.pt-BR.md)

Issues, commits and pull requests can be in English or Portuguese.

## Before you start

- **Small fix**: open the pull request directly.
- **New feature or change of behavior**: open an issue first, so nobody works on something that will not be accepted.
- **Security problem**: do not open an issue. See [SECURITY.md](SECURITY.md).

## Prepare the project

Follow [Development](docs/en/development.md). In short:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
powershell -ExecutionPolicy Bypass -File .\tools\test.ps1
```

## Rules of the code

1. Names, comments and texts of the screen are in English. Each text goes inside `T("…")`, and its Portuguese in `pt-BR.json`. See [Texts of the screen](docs/en/development.md#texts-of-the-screen).
2. One type per file, and the namespace is the path of the folder.
3. Screens do not use `AuraDock.Infrastructure`. The build fails if they do.
4. A comment explains why, never what.
5. No third-party packages in the app. See [ADR 0001](docs/en/adr/0001-csharp-wpf-no-dependencies.md).
6. Text that comes from outside is suspicious: names of files, output of the terminal, names of networks. See [ADR 0004](docs/en/adr/0004-security-model.md).

Where each thing goes is in [Architecture](docs/en/architecture.md).

## Branches

- `develop` has what goes into the next version. Create your branch from it, and open the pull request to it.
- `main` has what was released. It only receives `develop`, when a version is ready.

## Commits

Follow [Conventional Commits](https://www.conventionalcommits.org). The type is always in English. The description can be in English or Portuguese, but in only one of them per commit.

```text
feat(terminal): split a tab into two panes
fix(files): mantém a seleção depois de renomear
```

| Type | When |
|---|---|
| `feat` | Something new for who uses it |
| `fix` | Something that was wrong |
| `refactor` | The code changed and the behavior did not |
| `perf` | It became faster or lighter |
| `test`, `docs`, `build`, `ci`, `chore` | Tests, documents, build, automation and the rest |

The scope is the name of the context: `files`, `terminal`, `windowing`, `docking`, `theming`, `computer`. When a change breaks something that worked, put `!` after the type and explain it in the commit.

## Pull requests

- One subject each.
- `tools/test.ps1` passes, and new rules have tests.
- Documents change in both languages. If you only know one, write it and say so. Someone helps with the other.
- Tell how you tested it, with the version of Windows and the screens. Much of the app can only be checked by looking.
- What people will notice goes to the changelog.

Do not copy logos, icons, fonts, pictures or code of macOS, GNOME, KDE, Windows or any other product. If you use something from someone else, its license has to allow it, and it goes in [Notices](NOTICE.md).

By contributing, you agree that your code follows the [MIT license](LICENSE) of the project.
