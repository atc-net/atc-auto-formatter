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
    - [🔚 fix-trailing-newline](#-fix-trailing-newline)
    - [🖌️ fix-xaml-styling](#️-fix-xaml-styling)
  - [📁 Supported File Types](#-supported-file-types)
  - [🚫 Excluded Directories](#-excluded-directories)
  - [⚙️ Configuration](#️-configuration)
  - [📋 Requirements](#-requirements)
  - [🤝 How to Contribute](#-how-to-contribute)

## ✨ Features

- ✅ **Trailing Newline Removal** — Fixes SA1518 violations by stripping trailing `\r\n` / `\n` from code files
- ✅ **XAML Styling** — Applies consistent styling to `.xaml` and `.axaml` files *(coming soon)*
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

### 🔚 fix-trailing-newline

Removes trailing newline characters (`\r\n`, `\n`) from the end of files. This fixes **SA1518** StyleCop violations when `.editorconfig` has `insert_final_newline = false`.

**How it works:**
1. Reads the file as raw bytes
2. Strips all trailing `\r` and `\n` bytes
3. Writes back only if changes were made (idempotent)

> ⚠️ Before running, confirm your `.editorconfig` has `insert_final_newline = false`. If set to `true`, removing trailing newlines may conflict with your editor configuration.

### 🖌️ fix-xaml-styling

Applies consistent XAML styling to `.xaml` and `.axaml` files.

> 🚧 *This formatter is under development.*

## 📁 Supported File Types

| Extension | Formatters Applied |
|-----------|-------------------|
| `.cs` | 🔚 fix-trailing-newline |
| `.xaml` | 🔚 fix-trailing-newline, 🖌️ fix-xaml-styling |
| `.axaml` | 🔚 fix-trailing-newline, 🖌️ fix-xaml-styling |
| `.csproj` | 🔚 fix-trailing-newline |
| `.props` | 🔚 fix-trailing-newline |
| `.targets` | 🔚 fix-trailing-newline |
| `.editorconfig` | 🔚 fix-trailing-newline |
| `.slnx` | 🔚 fix-trailing-newline |
| `.sln` | 🔚 fix-trailing-newline |
| `.json` | 🔚 fix-trailing-newline |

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

## 📋 Requirements

- [.NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) or later

## 🤝 How to Contribute

[Contribution Guidelines](https://atc-net.github.io/introduction/about-atc#how-to-contribute)

[Coding Guidelines](https://atc-net.github.io/introduction/about-atc#coding-guidelines)