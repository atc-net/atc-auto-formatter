# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Atc.AutoFormatter is a .NET library and CLI tool for automated code file formatting. It formats XAML with XAML Styler settings and fixes final newlines as `.editorconfig` says, for developers, CI and coding agents (check mode, `--json`, `--stdin`).

## Build Commands

```bash
# Restore and build
dotnet restore
dotnet build

# Build in release mode
dotnet build -c Release

# Run tests
dotnet test -c Release --no-build

# Run a single test (xUnit v3 with Microsoft.Testing.Platform)
dotnet test --filter-method "TestMethodName"

# Clean build
dotnet clean -c Release && dotnet nuget locals all --clear
```

## Project Structure

- **Atc.AutoFormatter** - Core library: `FormatterEngine`, the formatters and `FormatterOptions`
- **Atc.AutoFormatter.CLI** - CLI tool published as the `atc-auto-formatter` .NET global tool
- **Atc.AutoFormatter.Tests** - Unit tests and process-level CLI tests (`test/Atc.AutoFormatter.Tests/Cli`)

The XAML engine is **not** in this repository: it is the `Atc.XamlToolkit.XamlStyler` package from
[atc-xaml-toolkit](https://github.com/atc-net/atc-xaml-toolkit). Settings resolution (`Settings.XamlStyler`
+ `.editorconfig`), the per-file result, the content guard and the safe write live there, in the
`Atc.XamlToolkit.XamlStyler.Processing` namespace (`XamlFileFormatter`, `XamlStylerSettingsResolver`,
`EditorConfigResolver`). Fix engine behaviour there, release it, then bump the package here.

All projects target .NET 10.

## Architecture

### FormatterEngine

`FormatterEngine.Run(paths, write)` formats files and folders and returns a `FormatRunResult`:
- A file named directly is always formatted; folders are walked, skipping `ExcludedDirectories`
  (bin, obj, .vs, .git, node_modules, TestResults) and filtering by `IncludePatterns` / `ExcludePatterns`
  (`Microsoft.Extensions.FileSystemGlobbing`; a pattern without `/` matches in every subfolder)
- `write: false` is check mode; nothing is thrown for a bad file, every problem is a result
- Results are sorted by path (ordinal), then formatter
- `FormatText(text, path)` formats text as if it were that file (used by `--stdin`)

### Formatters

Each formatter implements `IFileFormatter` (`Process(path, write)` and `FormatText(text, path)`,
both returning `FileFormatResult`):
- `XamlStylingFormatter` (`xaml`) - `.xaml`/`.axaml`; delegates to `XamlFileFormatter`
- `TrailingNewLineFormatter` (`trailing-newline`) - adds or removes the final newline as
  `insert_final_newline` in `.editorconfig` says; does nothing when it is not set

`FileFormatterFactory` creates the formatters selected by `FormatterOptions.Formatters` (empty = all).

### Extension-to-Formatter Mapping

| Extension | Formatters |
|-----------|------------|
| .cs, .csproj, .props, .targets, .editorconfig, .slnx, .sln, .json | trailing-newline |
| .xaml, .axaml | xaml (sets the final newline itself) |

### CLI Structure

Commands use Spectre.Console (Atc.Console.Spectre):
- `format [paths]` / `check [paths]` - both run `FormatRunner`; options in `FormatCommandSettings`
- `xaml-settings create [folder]` / `xaml-settings show <file>`
- Exit codes (`ConsoleExitStatusCodes` from Atc): 0 clean or formatted, 1 `check` found changes or any error,
  invalid arguments included (the app from `CommandAppFactory` exits with 1 for those)
- `--json`: the console logger writes to stdout, so JSON commands must not log; write with `JsonOutput`
- Console messages are `[LoggerMessage]` methods in `Logging/Log.cs`

### Local development against an unreleased engine

To try an `Atc.XamlToolkit.XamlStyler` change before it is released, pack it from atc-xaml-toolkit
into a local folder with a prerelease version (for example `4.2.0-local.*`), add that folder as a
source in a `nuget.config` here, and reference the prerelease version. Do not commit the
`nuget.config`, and switch back to a version on nuget.org before CI.

## Code Style

- Uses ATC coding rules (see `.editorconfig`) with strict analyzer settings
- File-scoped namespaces
- Nullable enabled throughout
- C# 14 / LangVersion 14.0
- Warnings treated as errors in Release builds
- Uses StyleCop, Meziantou, SonarAnalyzer, Atc.Analyzer, and other analyzers
- Files must not end with trailing newlines (SA1518)

## Versioning

Uses release-please for automatic version management. Version is defined in `Directory.Build.props` with release-please markers.

## Test Framework

Tests use:
- xUnit v3 with Microsoft.Testing.Platform
- AwesomeAssertions for assertions
- AutoFixture with xUnit3 integration for test data
- NSubstitute for mocking
- Atc.Test and Atc.XUnit utilities

Global usings for test projects are configured in `test/Directory.Build.props`.