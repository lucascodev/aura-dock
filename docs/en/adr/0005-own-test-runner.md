# 0005. A small test runner of our own

Date: 2026-12-23. Status: accepted.

## Context

The project has no third-party packages, and the tests need something to find and run them.

## Decision

`tests/AuraDock.Testing` has a runner with `[Fact]`, `[Theory]`, `[InlineData]` and `Assert`, with the same names and order of xUnit. Each test project is a program that runs its own tests.

## Alternatives

- **xUnit or MSTest**: complete and known, integrated with the editors and with `dotnet test`. It would be a package only of the tests, but would still be code of others running on the computer of who contributes.
- **Tests without a runner**: a list of checks in one file. It worked in the beginning, but nobody else could read it.

## Consequences

- Nothing to download, and tests start fast.
- `dotnet test` and the test window of the editors do not find them. Use `tools/test.ps1`.
- There is no parallel execution or coverage.
- If this becomes a limit, changing to xUnit means adding the package, changing `<Using Include="AuraDock.Testing" />` to `Xunit` and removing `Program.cs`.
