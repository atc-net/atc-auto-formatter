# ✂️ Trailing Newline Formatter

## 📋 Overview

The **Trailing Newline Formatter** (`trailing-newline`) makes the end of each file match
`insert_final_newline` in `.editorconfig`:

| `insert_final_newline` | What happens |
|------------------------|--------------|
| `false` | Every trailing `` / `
` is removed (fixes StyleCop **SA1518**) |
| `true` | A file that does not end with a line break gets one, with the line ending the file already uses |
| not set | The file is left alone |

> 💡 The ATC coding rules set `insert_final_newline = false` for every file, so in ATC repositories this
> formatter removes trailing line breaks — as it always did.

XAML files are not handled here: the [XAML Styling Formatter](format-xaml-styling.md) sets their final
newline from the same `.editorconfig` property.

---

## 🤔 Why Use This Formatter?

| Scenario | Without Formatter | With Formatter |
|----------|-------------------|----------------|
| SA1518 warnings in CI ⚠️ | ❌ Build warnings pile up | ✅ Zero SA1518 violations |
| Code review noise 🔍 | ❌ Diffs show a changed last line | ✅ Files end as `.editorconfig` says |

---

## ⚙️ How It Works

1. 📝 **Resolve** — `.editorconfig` files are read from the file's folder upwards until `root = true`, and the
   matching sections are applied, nearer files winning.
2. 📖 **Read** — The file is read as raw bytes, so its encoding is never touched.
3. ✂️ **Fix** — Trailing `` (0x0D) and `
` (0x0A) bytes are removed, or one line break is added.
4. 💾 **Write** — Only when something changed, and only in `format`; `check` just reports.

```
Original bytes:  [72, 101, 108, 108, 111, 13, 10, 13, 10]
                  H    e    l    l    o     
    

                                          ^^^^^^^^^^^^^^^^
                                          Removed when insert_final_newline = false

Result:          [72, 101, 108, 108, 111]
```

---

## 📁 Supported File Extensions

| Extension | File Type |
|-----------|-----------|
| `.cs` | 🔷 C# source |
| `.csproj` | 📦 C# project |
| `.props` | ⚙️ MSBuild properties |
| `.targets` | 🎯 MSBuild targets |
| `.editorconfig` | 📝 EditorConfig |
| `.slnx` / `.sln` | 🗂️ Solution |
| `.json` | 📋 JSON |

Change the list with `FormatterOptions.TrailingNewLineExtensions`.

---

## 💻 CLI Usage

```bash
# 🔄 Fix the final newline of every supported file under the current folder
atc-auto-formatter format --only trailing-newline

# 🔍 Report files that need it; exit code 1 if any
atc-auto-formatter check --only trailing-newline
```

### Example Output 🖥️

```
12:01:22:410 INF Formatted src/MyApp/Program.cs [trailing-newline]
12:01:22:412 INF Done: 128 file(s), 1 formatted, 0 error(s).
```

---

## 📚 Library Usage

```csharp
using Atc.AutoFormatter.Formatters;
using Atc.AutoFormatter.Options;

var formatter = new TrailingNewLineFormatter(new FormatterOptions());

var result = formatter.Process("/path/to/your/file.cs", write: true);

Console.WriteLine(result.Status); // Unchanged, Changed or Error
```

---

## 🔗 Related

- 🎨 [XAML Styling Formatter](format-xaml-styling.md) — Format XAML files
- 🏠 [Back to README](../README.md)