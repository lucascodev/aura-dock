# 0003. Organized by context

Date: 2026-12-23. Status: accepted.

## Context

The four layers were separate, but each one had files of different subjects in the same folder: 97 in `UseCases/Abstractions`, 75 in `Infrastructure/Native`, 38 in `Domain/Theming`. Changing one subject meant searching several long lists. Small pieces were also repeated, such as reading JSON (11 times).

## Decision

The layers stay. Inside each one, the folder is the context, with the same name in all of them. The map is in [Architecture](../architecture.md).

1. The namespace is the path of the folder.
2. One type per file.
3. The interface stays in the context that uses it, in `UseCases`. There is no folder only for interfaces.
4. Code goes to `Common` when two contexts need it, not before.
5. From about 15 files, the folder is divided by subject. `Native/Libraries` is the exception, with one file per library.
6. `Domain` references nobody, and `UseCases` references only `Domain`.
7. Objects are created in `Desktop/Composition`, the only folder of the screens that knows `Infrastructure`.
8. The name of a folder does not repeat a type or namespace of WPF.

## Alternatives

- **One project per context**: the compiler would guarantee the separation, but there would be more than 40 projects and a slower build.
- **Folders by kind (`Interfaces`, `Services`, `Views`)**: it is what existed, and it would grow the same way again.

## Consequences

- A subject has the same name in every layer.
- Moving a file requires changing its namespace.
- The build fails if a screen uses `Infrastructure` (`CheckLayers`, in the `Desktop` project). The exception is `App.xaml.cs`, which starts the app.
- Windows get what they need from the system in `WindowPlatform`, a global access defined once by the composition.
