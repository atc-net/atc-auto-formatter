# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Atc.AutoFormatter is a .NET library and CLI tool for automated code file formatting. It supports trailing newline removal (SA1518 fix) and XAML styling across .NET projects.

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

The solution contains the following projects:

- **Atc.AutoFormatter** - Core library with formatting logic and engine
- **Atc.AutoFormatter.CLI** - CLI tool published as `atc-auto-formatter` .NET global tool
- **Atc.XamlToolkit.XamlStyler** - XAML styling engine with hand-written markup extension parser (no Irony dependency), attribute reordering, indentation, and element formatting
- **Atc.AutoFormatter.Tests** - Unit tests for the core formatting library
- **Atc.XamlToolkit.XamlStyler.Tests** - Unit tests for the XAML styling engine

All projects target .NET 10.

## Architecture

### FormatterEngine

The main engine (`FormatterEngine.cs`) orchestrates file formatting:
- Accepts a file or directory path
- Walks directories recursively, skipping excluded directories (bin, obj, .vs, .git, node_modules)
- Dispatches files to appropriate formatters based on extension

### Formatters

Each formatter implements `IFileFormatter`:
- `TrailingNewLineFormatter` - Removes trailing newline characters (fixes SA1518)
- `XamlStylingFormatter` - Applies XAML styling to `.xaml`/`.axaml` files; delegates to `XamlStylerService` from `Atc.XamlToolkit.XamlStyler`

`FileFormatterFactory` maps file extensions to the appropriate set of formatters.

### XamlStylerService

The `XamlStylerService` (in `Atc.XamlToolkit.XamlStyler`) is the XAML formatting engine:
- Uses a hand-written markup extension parser (no Irony grammar dependency)
- Supports attribute reordering, indentation normalization, and element formatting
- Discovers `Settings.XamlStyler` config files by walking up the directory tree from the formatted file
- Falls back to sensible defaults when no config is found

### Extension-to-Formatter Mapping

| Extension | Formatters |
|-----------|------------|
| .cs, .csproj, .props, .targets, .editorconfig, .slnx, .sln, .json | TrailingNewLine |
| .xaml, .axaml | TrailingNewLine, XamlStyling |

### CLI Structure

Commands use Spectre.Console:
- `format [path]` - Format files in a directory or a single file

### Configuration

`FormatterOptions` controls which extensions and directories are processed. Defaults match common .NET project layouts.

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
- FluentAssertions for assertions
- AutoFixture with xUnit3 integration for test data
- NSubstitute for mocking
- Atc.Test and Atc.XUnit utilities

Global usings for test projects are configured in `test/Directory.Build.props`.