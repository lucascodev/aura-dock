# Technical documents

[Português](../pt-BR/README.md)

| Document | What it answers |
|---|---|
| [User guide](user-guide.md) | How to use and customize it |
| [Requirements](requirements.md) | What it must do, and how well |
| [Architecture](architecture.md) | How the code is divided and where each thing goes |
| [Development](development.md) | How to prepare the computer, build, run and find problems |
| [Tests](testing.md) | What is tested, how, and what must be checked by eye |
| [Releases](releasing.md) | How a version is numbered, packaged and published |
| [Code signing policy](code-signing.md) | Who approves a release, and what is signed |
| [Brand](brand.md) | How to use the symbol, the name, the colors and the voice |

## Decisions

Each important choice has a record of its context, the alternatives and the consequences.

| Decision | Summary |
|---|---|
| [0001](adr/0001-csharp-wpf-no-dependencies.md) | C# and WPF, with no third-party packages |
| [0002](adr/0002-one-app-with-styles.md) | One app with styles, instead of one app per system |
| [0003](adr/0003-organized-by-context.md) | Folders by context inside each layer |
| [0004](adr/0004-security-model.md) | Security model |
| [0005](adr/0005-own-test-runner.md) | A small test runner of our own |
| [0006](adr/0006-updates.md) | Updates from GitHub, only when asked |

To record another one, copy the [template](adr/template.md) with the next number.
