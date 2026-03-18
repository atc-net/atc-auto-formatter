# ✂️ Trailing Newline Formatter

## 📋 Overview

The **Trailing Newline Formatter** removes trailing newline characters (`\n` and `\r`) from the end of source files. This ensures compliance with **SA1518** (StyleCop rule) and `.editorconfig` settings where `insert_final_newline = false`.

> 💡 Many .NET projects enforce `insert_final_newline = false` via `.editorconfig`. This formatter automatically strips any trailing blank lines that violate that rule.

---

## 🤔 Why Use This Formatter?

| Scenario | Without Formatter | With Formatter |
|----------|-------------------|----------------|
| SA1518 warnings in CI ⚠️ | ❌ Build warnings pile up | ✅ Zero SA1518 violations |
| Inconsistent line endings 🔄 | ❌ Git diffs show phantom changes | ✅ Clean, consistent files |
| Code review noise 🔍 | ❌ Reviewers flag trailing whitespace | ✅ No trailing newline distractions |

StyleCop rule **SA1518** states:

> *The code file has blank lines at the end of the file. Remove the blank lines from the end of the file.*

When your `.editorconfig` specifies `insert_final_newline = false`, files should **not** end with trailing newline characters. This formatter enforces that rule automatically. 🎯

---

## ⚙️ How It Works

The formatter operates at the **byte level** for maximum performance and encoding safety:

1. 📖 **Read** — The entire file is read as a raw byte array via `File.ReadAllBytes`
2. 🔍 **Scan** — Starting from the last byte, it walks backwards trimming any `\n` (0x0A) or `\r` (0x0D) bytes
3. 🧮 **Compare** — If the trimmed length equals the original length, the file is already clean — no write occurs ✨
4. 💾 **Write** — If trailing bytes were found, the trimmed byte slice is written back via `File.WriteAllBytes`

```
Original bytes:  [72, 101, 108, 108, 111, 13, 10, 13, 10]
                  H    e    l    l    o   \r  \n  \r  \n
                                          ^^^^^^^^^^^^^^^^
                                          Trailing bytes removed!

Trimmed bytes:   [72, 101, 108, 108, 111]
                  H    e    l    l    o
```

### 🔑 Key Design Decisions

- 🚀 **Byte-level processing** — No string encoding/decoding means zero risk of encoding corruption
- ⚡ **No-op for clean files** — Files without trailing newlines are untouched (no unnecessary writes)
- 📦 **Empty file guard** — Zero-length files are skipped immediately
- 🎯 **Slice-based write** — Uses `bytes[..trimmedLength]` for efficient memory usage

---

## 📁 Supported File Extensions

The formatter processes the following file types by default:

| Extension | File Type | Example |
|-----------|-----------|---------|
| 📝 `.cs` | C# source files | `Program.cs` |
| 🎨 `.xaml` | WPF/UWP/MAUI XAML files | `MainWindow.xaml` |
| 🖌️ `.axaml` | Avalonia XAML files | `MainView.axaml` |
| 🏗️ `.csproj` | C# project files | `MyApp.csproj` |
| ⚙️ `.props` | MSBuild property files | `Directory.Build.props` |
| 🎯 `.targets` | MSBuild target files | `Build.targets` |
| 📐 `.editorconfig` | EditorConfig files | `.editorconfig` |
| 📦 `.slnx` | Solution XML files | `MySolution.slnx` |
| 📦 `.sln` | Solution files | `MySolution.sln` |
| 📋 `.json` | JSON files | `appsettings.json` |

---

## 🔧 Configuration via FormatterOptions

You can customize which file extensions are processed through the `FormatterOptions` class:

```csharp
var options = new FormatterOptions
{
    // 🎛️ Override the default extension list
    TrailingNewLineExtensions =
    [
        ".cs",
        ".xaml",
        ".axaml",
        ".csproj",
        ".props",
        ".targets",
        ".editorconfig",
        ".slnx",
        ".sln",
        ".json",
        ".xml",        // ➕ Add your own!
        ".razor",      // ➕ Razor files too!
    ],
};
```

### 📂 Excluded Directories

When running against a directory, the formatter engine automatically skips these directories:

| Directory | Reason |
|-----------|--------|
| 🗑️ `bin` | Build output |
| 🗑️ `obj` | Intermediate build files |
| 🙈 `.vs` | Visual Studio settings |
| 🔒 `.git` | Git repository data |
| 📦 `node_modules` | Node.js dependencies |

These can also be customized via `FormatterOptions.ExcludedDirectories`.

---

## 📸 Before & After

### Before ❌

```csharp
namespace MyApp;

public class Hello
{
    public void Greet() => Console.WriteLine("Hi!");
}
⏎
⏎
```

> ⚠️ File ends with two trailing newline characters

### After ✅

```csharp
namespace MyApp;

public class Hello
{
    public void Greet() => Console.WriteLine("Hi!");
}
```

> 🎉 Trailing newlines removed — SA1518 satisfied!

---

## 📋 Prerequisites

### `.editorconfig` Setting

Make sure your `.editorconfig` includes this rule:

```ini
# 🔧 Root .editorconfig
root = true

[*]
insert_final_newline = false
```

### StyleCop Configuration

SA1518 should be enabled (it is by default) in your analyzer configuration:

```xml
<!-- 📦 In your .csproj or Directory.Build.props -->
<PackageReference Include="StyleCop.Analyzers" Version="1.2.*">
  <PrivateAssets>all</PrivateAssets>
  <IncludeAssets>runtime; build; native; contentfiles; analyzers</IncludeAssets>
</PackageReference>
```

---

## 💻 CLI Usage

### Install the Tool 📥

```bash
dotnet tool install -g atc-auto-formatter
```

### Format a Directory 📂

```bash
# 🔄 Format all supported files in the current directory (recursively)
atc-auto-formatter format

# 🔄 Format all supported files in a specific directory
atc-auto-formatter format /path/to/your/project

# 🔄 Format a single file
atc-auto-formatter format /path/to/your/file.cs
```

### Example Output 🖥️

```
Formatting: /path/to/your/project
  [format-trailing-newline] Fixed: /path/to/your/project/Program.cs
  [format-trailing-newline] Fixed: /path/to/your/project/App.xaml
Done. 2 file(s) modified.
```

---

## 📚 Library Usage

You can use the formatter directly in your own .NET code:

### Using the FormatterEngine 🏗️

```csharp
using Atc.AutoFormatter;
using Atc.AutoFormatter.Options;

// 🎛️ Configure options
var options = new FormatterOptions
{
    TrailingNewLineExtensions = [".cs", ".xaml", ".csproj", ".json"],
};

// 🚀 Create the engine and format
var engine = new FormatterEngine(options);
var modifiedCount = engine.Format("/path/to/your/project");

Console.WriteLine($"✅ {modifiedCount} file(s) modified.");
```

### Using TrailingNewLineFormatter Directly 🎯

```csharp
using Atc.AutoFormatter.Formatters;
using Atc.AutoFormatter.Options;

var options = new FormatterOptions();
var formatter = new TrailingNewLineFormatter(options);

// 🔍 Check if a file extension is supported
if (formatter.CanProcess(".cs"))
{
    // ✂️ Process the file — returns true if modified
    var wasModified = formatter.Process("/path/to/your/file.cs");

    if (wasModified)
    {
        Console.WriteLine("🎉 Trailing newlines removed!");
    }
    else
    {
        Console.WriteLine("✨ File was already clean.");
    }
}
```

---

## 🔗 Related

- 📖 [XAML Styling Formatter](format-xaml-styling.md) — Format and beautify XAML files
- 🏠 [Back to README](../README.md)
