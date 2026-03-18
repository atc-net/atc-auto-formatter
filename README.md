[![NuGet Version](https://img.shields.io/nuget/v/atc.autoformatter.svg?logo=nuget&style=for-the-badge)](https://www.nuget.org/packages/atc.autoformatter)

# 🎨 Atc.AutoFormatter

A cross-platform .NET library and CLI tool for automated code file formatting — including trailing newline fixes (SA1518) and XAML styling — targeting .NET projects.

## 📋 Table of Contents

- [🎨 Atc.AutoFormatter](#-atcautoformatter)
  - [📋 Table of Contents](#-table-of-contents)
  - [✨ Features](#-features)
  - [🚀 Getting Started](#-getting-started)
    - [📦 Library Installation](#-library-installation)
    - [🔧 CLI Installation](#-cli-installation)
  - [📖 Usage](#-usage)
    - [🖥️ CLI Usage](#️-cli-usage)
    - [📚 Library Usage](#-library-usage)
  - [🔨 Formatters](#-formatters)
    - [🔚 format-trailing-newline](#-format-trailing-newline)
    - [🖌️ format-xaml-styling](#️-format-xaml-styling)
  - [📁 Supported File Types](#-supported-file-types)
  - [🚫 Excluded Directories](#-excluded-directories)
  - [⚙️ Configuration](#️-configuration)
  - [📋 Requirements](#-requirements)
  - [🤝 How to Contribute](#-how-to-contribute)

## ✨ Features

- ✅ **Trailing Newline Removal** — Fixes SA1518 violations by stripping trailing `\r\n` / `\n` from code files
- ✅ **XAML Styling** — Applies consistent styling to `.xaml` and `.axaml` files powered by [Atc.XamlToolkit.XamlStyler](https://github.com/atc-net/atc-xaml-toolkit)
- ✅ **Recursive Directory Processing** — Walk entire project trees with smart directory exclusions
- ✅ **Single File Mode** — Format a single file when you don't need the full sweep
- ✅ **Cross-Platform CLI** — Global .NET tool installable via `dotnet tool install`
- ✅ **Embeddable Library** — Use `Atc.AutoFormatter` as a NuGet package in your own tools and pipelines

## 🚀 Getting Started

### 📦 Library Installation

```bash
dotnet add package Atc.AutoFormatter
```

### 🔧 CLI Installation

```bash
dotnet tool install -g atc-auto-formatter
```

## 📖 Usage

### 🖥️ CLI Usage

Format the current directory recursively:

```bash
atc-auto-formatter format .
```

Format a specific project folder:

```bash
atc-auto-formatter format src/MyProject
```

Format a single file:

```bash
atc-auto-formatter format src/MyProject/Program.cs
```

### 📚 Library Usage

Use the library directly in your own tools:

```csharp
using Atc.AutoFormatter;
using Atc.AutoFormatter.Options;

var options = new FormatterOptions();
var engine = new FormatterEngine(options);

// Format a directory recursively
var fixedCount = engine.Format(@"C:\MyProject\src");

Console.WriteLine($"Fixed {fixedCount} file(s).");
```

With dependency injection and logging:

```csharp
using Atc.AutoFormatter;
using Atc.AutoFormatter.Options;
using Microsoft.Extensions.Logging;

using var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());

var options = new FormatterOptions();
var engine = new FormatterEngine(options, loggerFactory.CreateLogger<FormatterEngine>());

engine.Format(".");
```

## 🔨 Formatters

### 🔚 format-trailing-newline

Removes trailing newline characters (`\r\n`, `\n`) from the end of files. This fixes **SA1518** StyleCop violations when `.editorconfig` has `insert_final_newline = false`.

**How it works:**
1. Reads the file as raw bytes
2. Strips all trailing `\r` and `\n` bytes
3. Writes back only if changes were made (idempotent)

> ⚠️ Before running, confirm your `.editorconfig` has `insert_final_newline = false`. If set to `true`, removing trailing newlines may conflict with your editor configuration.

📖 [Detailed documentation](docs/format-trailing-newline.md)

### 🖌️ format-xaml-styling

Applies consistent XAML styling to `.xaml` and `.axaml` files using the [Atc.XamlToolkit.XamlStyler](https://github.com/atc-net/atc-xaml-toolkit) engine (maintained in the [atc-xaml-toolkit](https://github.com/atc-net/atc-xaml-toolkit) repository).

**Key features:**
- 🔀 **Attribute reordering** — Sorts attributes into a consistent, configurable order
- 📐 **Indentation** — Normalizes indentation for elements and attributes
- 🧩 **Element formatting** — Enforces line-break and self-closing rules
- ⚙️ **Settings.XamlStyler** — Discovers and applies per-project config files automatically
- 🚫 **Zero external dependencies** — Hand-written markup extension parser (no Irony)
- 🔄 **Compatible** — Drop-in compatible with [Xavalon/XamlStyler](https://github.com/Xavalon/XamlStyler) config files and Visual Studio extension

📖 [Detailed documentation](docs/format-xaml-styling.md)

## 📁 Supported File Types

| Extension | Formatters Applied |
|-----------|-------------------|
| `.cs` | 🔚 format-trailing-newline |
| `.xaml` | 🔚 format-trailing-newline, 🖌️ format-xaml-styling |
| `.axaml` | 🔚 format-trailing-newline, 🖌️ format-xaml-styling |
| `.csproj` | 🔚 format-trailing-newline |
| `.props` | 🔚 format-trailing-newline |
| `.targets` | 🔚 format-trailing-newline |
| `.editorconfig` | 🔚 format-trailing-newline |
| `.slnx` | 🔚 format-trailing-newline |
| `.sln` | 🔚 format-trailing-newline |
| `.json` | 🔚 format-trailing-newline |

## 🚫 Excluded Directories

The following directories are automatically skipped during recursive processing:

| Directory | Reason |
|-----------|--------|
| `bin` | 🏗️ Build output |
| `obj` | 🏗️ Intermediate build output |
| `.vs` | 🔧 Visual Studio metadata |
| `.git` | 📂 Git repository data |
| `node_modules` | 📦 Node.js dependencies |

## ⚙️ Configuration

Customize behavior via `FormatterOptions`:

```csharp
var options = new FormatterOptions
{
    TrailingNewLineExtensions = [".cs", ".xaml", ".csproj"],
    XamlStylingExtensions = [".xaml"],
    ExcludedDirectories = ["bin", "obj", ".git", "node_modules", "dist"],
};

var engine = new FormatterEngine(options);
engine.Format(".");
```

### 🔤 UTF-8 BOM Handling

By default, `Atc.AutoFormatter` preserves the original BOM (Byte Order Mark) state of each file — if a file has a BOM it keeps it, if it doesn't it stays without one.

The 3rd-party [XamlStyler](https://github.com/Xavalon/XamlStyler) Visual Studio extension unconditionally adds a UTF-8 BOM to every file it writes. This is a known upstream issue. When both tools are used on the same codebase (e.g. developers using XamlStyler on save in Visual Studio, while AI agents use `atc-auto-formatter`), the BOM difference causes ping-pong diffs on every commit.

To avoid this during migration, set `ForceUtf8Bom = true`:

```csharp
var options = new FormatterOptions
{
    ForceUtf8Bom = true, // Match 3rd-party XamlStyler BOM behavior
};
```

> ⚠️ `ForceUtf8Bom` defaults to `false` because preserving original BOM state is the correct behavior. We are waiting for the upstream XamlStyler to fix their BOM handling — once that is resolved, this option can be left at its default.

### 🖌️ XAML Styling Configuration

The XAML styling formatter supports per-project configuration via `Settings.XamlStyler` files. Place a `Settings.XamlStyler` file in your project or solution root to customize formatting rules.

The formatter discovers config files by walking up the directory tree from the file being formatted. If no config file is found, sensible defaults are used.

## 📋 Requirements

- [.NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) or later

## 🤝 How to Contribute

[Contribution Guidelines](https://atc-net.github.io/introduction/about-atc#how-to-contribute)

[Coding Guidelines](https://atc-net.github.io/introduction/about-atc#coding-guidelines)