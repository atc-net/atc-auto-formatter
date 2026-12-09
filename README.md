[![NuGet Version](https://img.shields.io/nuget/v/atc.autoformatter.svg?logo=nuget&style=for-the-badge)](https://www.nuget.org/packages/atc.autoformatter)

# 🎨 Atc.AutoFormatter

A .NET library and CLI tool that formats XAML with [XAML Styler](https://github.com/Xavalon/XamlStyler)
settings and fixes final newlines as `.editorconfig` says. Made for developers, CI and coding agents:
`check` exit codes, a JSON result, and formatting text from standard input.

## 📋 Table of Contents

- [🎨 Atc.AutoFormatter](#-atcautoformatter)
  - [📋 Table of Contents](#-table-of-contents)
  - [✨ Features](#-features)
  - [🚀 Getting Started](#-getting-started)
  - [🖥️ Commands](#️-commands)
    - [format and check](#format-and-check)
    - [xaml-settings](#xaml-settings)
    - [Exit codes](#exit-codes)
  - [⚙️ Environment Variables](#️-environment-variables)
  - [🤖 For Coding Agents](#-for-coding-agents)
  - [🤝 Working alongside the Visual Studio XAML Styler extension](#-working-alongside-the-visual-studio-xaml-styler-extension)
  - [🔨 Formatters](#-formatters)
  - [📚 Library Usage](#-library-usage)
  - [📋 Requirements](#-requirements)
  - [🤝 How to Contribute](#-how-to-contribute)

## ✨ Features

- ✅ **XAML formatting** — `.xaml` and `.axaml` with [Atc.XamlToolkit.XamlStyler](https://github.com/atc-net/atc-xaml-toolkit), reading the same `Settings.XamlStyler` as the Visual Studio extension
- ✅ **Follows `.editorconfig`** — indentation, line endings, final newline and byte order mark
- ✅ **Check mode** — exit code 1 when a file needs formatting, for CI and pre-commit hooks
- ✅ **JSON result** — `--json` for scripts and coding agents, with line and column for invalid XAML
- ✅ **Standard input** — `--stdin <path>` formats text without touching a file
- ✅ **Safe** — a content guard refuses any change that would lose an element, attribute, text or comment; files are written through a temporary file
- ✅ **Filters** — `--only`, `--include`, `--exclude`; `bin`, `obj`, `.git`, `.vs`, `node_modules` and `TestResults` are skipped

## 🚀 Getting Started

```bash
dotnet tool install -g atc-auto-formatter

# Write Settings.XamlStyler at the solution or repository root, indentation from .editorconfig
atc-auto-formatter xaml-settings create

# Format every XAML file under the current folder
atc-auto-formatter format --only xaml
```

## 🖥️ Commands

### format and check

```bash
atc-auto-formatter format [PATHS...] [OPTIONS]   # format and write
atc-auto-formatter check  [PATHS...] [OPTIONS]   # report only
```

| Option | Meaning |
|--------|---------|
| `PATHS` | Files and folders; default the current folder. A file named here is always formatted |
| `--only <FORMATTER>` | Run only `xaml` or `trailing-newline`; can be repeated |
| `--include <GLOB>` | Only files matching the glob, relative to each folder; a glob without `/` matches in every subfolder |
| `--exclude <GLOB>` | Skip files matching the glob, or everything in a folder it names |
| `--config <FILE>` | Use this XAML Styler settings file for every XAML file |
| `--search-to-drive-root` | Search for `Settings.XamlStyler` past the solution or repository folder |
| `--no-editorconfig` | Ignore `.editorconfig` |
| `--stdin <PATH>` | Format standard input as if it were this file; `format` writes the result to standard output |
| `--json` | Write only a JSON result to standard output |

```
19:42:23:890 Needs formatting: src\MyApp\Views\SettingsView.xaml [xaml]
19:42:23:897 Done: 4 file(s) checked, 1 need formatting, 0 error(s).
```

### xaml-settings

```bash
# Write Settings.XamlStyler with every setting (refuses to replace one without --force)
atc-auto-formatter xaml-settings create [FOLDER] [--force] [--no-editorconfig]

# Show the settings a XAML file is formatted with, and where each value comes from
atc-auto-formatter xaml-settings show <FILE> [--json]
```

### Exit codes

| Code | Meaning |
|------|---------|
| `0` | Nothing to do, or everything was formatted |
| `1` | `check` found files that need formatting, or an error: invalid XAML, an unreadable file, an invalid `Settings.XamlStyler` or invalid arguments |

With `--json`, the `changed` and `errors` counts tell the two apart.

## ⚙️ Environment Variables

| Variable | Description |
|----------|-------------|
| `ATC_AUTO_FORMATTER_NO_UPDATE_CHECK=1` | Disable the NuGet update check on startup |

In a terminal, the tool starts with the ATC banner and checks nuget.org for a newer version, for at most 2 seconds.
When there is one, it shows the `dotnet tool update -g atc-auto-formatter` command.

The banner and the update check are skipped when the output is redirected (a pipe, a CI log, a coding agent) and
for `--json`, `--stdin` and `--version`, so standard output holds only the result. The update check is also
suppressed in CI environments (`CI` set to `true` or `1`).

## 🤖 For Coding Agents

After editing XAML, run:

```bash
atc-auto-formatter format src/MyApp --only xaml --json
```

```json
{
  "command": "format",
  "files": 42,
  "changed": 1,
  "errors": 1,
  "formatters": { "xaml": { "files": 42, "changed": 1, "errors": 1 } },
  "results": [
    { "path": "C:\\Repo\\src\\MyApp\\Views\\Broken.xaml", "formatter": "xaml", "status": "error", "written": false, "message": "Invalid XAML: ...", "line": 3, "column": 3 },
    { "path": "C:\\Repo\\src\\MyApp\\Views\\MainView.xaml", "formatter": "xaml", "status": "changed", "written": true }
  ]
}
```

- `results` lists only files that changed, failed or have warnings; the counts cover every file.
- Results are sorted by path, so the output is stable between runs.
- No banner or update check is written when the output is redirected, so an agent reads only the result.
- To format text that is not saved yet: `atc-auto-formatter format --stdin Views/MainView.xaml < draft.xaml`.

## 🤝 Working alongside the Visual Studio XAML Styler extension

- **Same settings:** both read the nearest `Settings.XamlStyler`. The search stops at the folder with the
  solution or `.git`, like the extension's. Commit one at the solution root (`xaml-settings create`).
- **Same output:** with the same settings, the text matches XamlStyler.Console 3.2501.8 on all 565
  XAML files of atc-wpf.
- **`.editorconfig` decides the rest:** this tool keeps a file's line endings and byte order mark unless
  `end_of_line` or `charset` says otherwise, and sets the final newline from `insert_final_newline`.
- **Stable:** every atc-wpf file is stable after one pass, so the text of a file formatted on save in
  Visual Studio passes `check`.
- **Byte order mark:** XamlStyler.Console writes one to every file it changes. The Visual Studio
  extension did not, in a test with `charset = utf-8`: the file it saved passed `check` unchanged.

📖 [XAML Styling Formatter](docs/format-xaml-styling.md) has the settings, precedence and examples.

## 🔨 Formatters

| Name | Files | What it does |
|------|-------|--------------|
| `xaml` | `.xaml`, `.axaml` | XAML Styler formatting, plus line endings, final newline and byte order mark from `.editorconfig` — 📖 [docs](docs/format-xaml-styling.md) |
| `trailing-newline` | `.cs`, `.csproj`, `.props`, `.targets`, `.editorconfig`, `.slnx`, `.sln`, `.json` | Adds or removes the final newline as `insert_final_newline` says; nothing when it is not set — 📖 [docs](docs/format-trailing-newline.md) |

## 📚 Library Usage

```bash
dotnet add package Atc.AutoFormatter
```

```csharp
using Atc.AutoFormatter;
using Atc.AutoFormatter.Formatters;
using Atc.AutoFormatter.Options;

var engine = new FormatterEngine(new FormatterOptions
{
    Formatters = [FormatterNames.Xaml],
    ExcludePatterns = ["Generated"],
});

var run = engine.Run(["src"], write: false); // write: false is check mode

foreach (var result in run.Results)
{
    Console.WriteLine($"{result.Status} {result.FilePath} {result.Message}");
}
```

## 📋 Requirements

- [.NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) or later

## 🤝 How to Contribute

[Contribution Guidelines](https://atc-net.github.io/introduction/about-atc#how-to-contribute)

[Coding Guidelines](https://atc-net.github.io/introduction/about-atc#coding-guidelines)