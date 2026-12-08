# 🎨 XAML Styling Formatter

## 📋 Overview

The **XAML Styling Formatter** automatically formats and beautifies XAML files, bringing consistent attribute ordering, indentation, element formatting, and styling to your WPF, UWP, MAUI, and Avalonia projects. 🚀

It handles everything from attribute reordering and line-breaking rules to markup extension formatting, comment padding, thickness normalization, and more — all configurable via a simple JSON settings file.

---

## ⚡ Powered by Atc.XamlToolkit.XamlStyler

Under the hood, this formatter is powered by **`Atc.XamlToolkit.XamlStyler`**, a clean-room port of the popular [Xavalon/XamlStyler](https://github.com/Xavalon/XamlStyler) project.

### 🏆 Key Highlights

| Feature | Details |
|---------|---------|
| 🔋 **Zero external dependencies** | No Irony parser, no Newtonsoft.Json — pure .NET |
| 🎯 **Multi-target** | `netstandard2.0` + `net10.0` |
| 🤝 **Same output as XAML Styler** | Same `Settings.XamlStyler` keys; on the 565 XAML files of atc-wpf the text is identical to XamlStyler.Console 3.2501.8 |
| 📝 **Follows `.editorconfig`** | Indentation, line endings, final newline and byte order mark; files keep their own when `.editorconfig` says nothing |
| 🛡️ **Content guard** | A file is not written if an element, attribute, text or comment would be lost |
| 💾 **Safe writes** | Written through a temporary file; an error in one file never stops the run |
| 🐛 **Fixed upstream bugs** | Content-loss and escaping bugs of the original are fixed |

---

## 📁 Supported File Extensions

| Extension | Platform | Example |
|-----------|----------|---------|
| 🎨 `.xaml` | WPF / UWP / MAUI | `MainWindow.xaml`, `App.xaml` |
| 🖌️ `.axaml` | Avalonia UI | `MainView.axaml`, `Styles.axaml` |

> 💡 The XAML formatter sets the final newline of XAML files itself, from `insert_final_newline` in `.editorconfig`; the [Trailing Newline Formatter](format-trailing-newline.md) does not touch them.

---

## 🔧 Configuration via `Settings.XamlStyler`

The XAML Styling Formatter is configured through a JSON file named **`Settings.XamlStyler`**. Place this file in your solution or project root directory.

### 📂 Config File Discovery

The nearest `Settings.XamlStyler` wins, searching upwards from the XAML file. The search stops at the
first folder that holds a solution (`*.sln`, `*.slnx`), a `.vs` folder or a `.git` folder — that folder
itself is still searched. This matches the Visual Studio extension, which looks up to the solution
folder, and means a stray file in `C:\Projects` is never picked up.

```
📁 C:\Projects\MyApp\src\Views\MainWindow.xaml   ← File being formatted
   ⬆️ Looks for Settings.XamlStyler in:
   📁 C:\Projects\MyApp\src\Views\               ← Check here first
   📁 C:\Projects\MyApp\src\                     ← Then here
   📁 C:\Projects\MyApp\                         ← Has MyApp.slnx or .git: last folder searched
```

- `--search-to-drive-root` searches on past that folder (the extension's "Search to drive root" option).
- `--config <file>` uses one file for every XAML file and skips the search.

### 🥇 Precedence

| Order | Source | Example |
|-------|--------|---------|
| 1 | `Settings.XamlStyler` | every key the file sets |
| 2 | `.editorconfig` | `indent_size` / `indent_style` when the file does not set `IndentSize` / `IndentWithTabs`; `end_of_line`, `insert_final_newline`, `charset` |
| 3 | Defaults | the upstream XAML Styler defaults |

`atc-auto-formatter xaml-settings show <file>` prints every value and where it came from.

An invalid `Settings.XamlStyler` is an error: the files it applies to are reported and not formatted,
instead of being formatted with the defaults.

### 📝 Example `Settings.XamlStyler`

```json
{
  "AttributesTolerance": 2,
  "KeepFirstAttributeOnSameLine": true,
  "MaxAttributeCharactersPerLine": 0,
  "MaxAttributesPerLine": 1,
  "IndentSize": 4,
  "IndentWithTabs": false,
  "EnableAttributeReordering": true,
  "OrderAttributesByName": true,
  "PutEndingBracketOnNewLine": false,
  "RemoveEndingTagOfEmptyElement": true,
  "SpaceBeforeClosingSlash": true,
  "FormatMarkupExtension": true,
  "CommentPadding": 2,
  "ThicknessSeparator": 2
}
```

`atc-auto-formatter xaml-settings create` writes a file like this at the solution or repository root,
with every setting and the indentation taken from `.editorconfig`. Commit it, so the Visual Studio
extension, the CLI and every developer format alike. 🎛️

---

## 📊 Configuration Options

### 🔤 Indentation

| JSON Property | Type | Default | Description |
|---------------|------|---------|-------------|
| `IndentSize` | `int` | `4` | 📏 Number of spaces per indentation level |
| `IndentWithTabs` | `bool?` | `null` | ↔️ Use tabs instead of spaces for indentation. When not set, `indent_style` in `.editorconfig` decides; otherwise spaces |

### 🏷️ Attribute Formatting

| JSON Property | Type | Default | Description |
|---------------|------|---------|-------------|
| `AttributesTolerance` | `int` | `2` | 🔢 Maximum number of attributes allowed on a single line before wrapping |
| `KeepFirstAttributeOnSameLine` | `bool` | `false` | 📌 Keep the first attribute on the same line as the element tag |
| `MaxAttributeCharactersPerLine` | `int` | `0` | 📐 Maximum total character count for attributes on a single line (0 = unlimited) |
| `MaxAttributesPerLine` | `int` | `1` | 🔢 Maximum number of attributes per line when wrapping |
| `NewlineExemptionElements` | `string` | `"RadialGradientBrush, GradientStop, LinearGradientBrush, ScaleTransform, SkewTransform, RotateTransform, TranslateTransform, Trigger, Condition, Setter"` | 🚫 Comma-separated list of elements exempt from attribute newline rules |
| `SeparateByGroups` | `bool` | `false` | 📑 Insert blank lines between attribute order rule groups |
| `AttributeIndentation` | `int` | `0` | ➡️ Extra indentation (in spaces) for attributes (0 = align with element tag) |
| `AttributeIndentationStyle` | `enum` | `Spaces` | 🔠 Attribute indentation style: `Mixed` (0) or `Spaces` (1) |
| `RemoveDesignTimeReferences` | `bool` | `false` | 🗑️ Remove design-time references (`d:` namespace attributes) |
| `IgnoreDesignTimeReferencePrefix` | `bool` | `false` | 🙈 Ignore design-time reference prefix during attribute reordering |

### 🔄 Attribute Reordering

| JSON Property | Type | Default | Description |
|---------------|------|---------|-------------|
| `EnableAttributeReordering` | `bool` | `true` | 🔀 Enable automatic attribute reordering based on rule groups |
| `AttributeOrderingRuleGroups` | `string[]` | *(see below)* | 📋 Ordered groups of attribute patterns for reordering |
| `OrderAttributesByName` | `bool` | `true` | 🔤 Alphabetically sort attributes within each rule group |
| `FirstLineAttributes` | `string` | `""` | ⬆️ Comma-separated attributes that should always appear on the first line |

<details>
<summary>📋 Default AttributeOrderingRuleGroups (click to expand)</summary>

```json
[
  "x:Class",
  "xmlns, xmlns:x",
  "xmlns:*",
  "x:Key, Key, x:Name, Name, x:Uid, Uid, Title",
  "Grid.Row, Grid.RowSpan, Grid.Column, Grid.ColumnSpan, Canvas.Left, Canvas.Top, Canvas.Right, Canvas.Bottom",
  "Width, Height, MinWidth, MinHeight, MaxWidth, MaxHeight",
  "Margin, Padding, HorizontalAlignment, VerticalAlignment, HorizontalContentAlignment, VerticalContentAlignment, Panel.ZIndex",
  "*:*, *",
  "PageSource, PageIndex, Offset, Color, TargetName, Property, Value, StartPoint, EndPoint",
  "mc:Ignorable, d:IsDataSource, d:LayoutOverrides, d:IsStaticText",
  "Storyboard.*, From, To, Duration"
]
```

</details>

### 🏗️ Element Formatting

| JSON Property | Type | Default | Description |
|---------------|------|---------|-------------|
| `PutEndingBracketOnNewLine` | `bool` | `false` | ⬇️ Place the closing `>` or `/>` on a new line |
| `RemoveEndingTagOfEmptyElement` | `bool` | `true` | ✂️ Convert `<Element></Element>` to self-closing `<Element />` |
| `SpaceBeforeClosingSlash` | `bool` | `true` | ⬜ Add a space before `/>` in self-closing elements |
| `RootElementLineBreakRule` | `enum` | `Default` | 📏 Line break rule for the root element: `Default` (0), `Always` (1), or `Never` (2) |

### 🔀 Element Reordering

| JSON Property | Type | Default | Description |
|---------------|------|---------|-------------|
| `ReorderVSM` | `enum` | `Last` | 🎛️ Position of VisualStateManager: `None` (0), `First` (1), or `Last` (2) |
| `ReorderGridChildren` | `bool` | `false` | 🔲 Reorder Grid children by `Grid.Row` then `Grid.Column` |
| `ReorderCanvasChildren` | `bool` | `false` | 🖼️ Reorder Canvas children by `Canvas.Left` then `Canvas.Top` |
| `ReorderSetters` | `enum` | `None` | 🔧 Reorder setters: `None` (0), `Property` (1), `TargetName` (2), or `TargetNameThenProperty` (3) |

### 🔗 Markup Extension

| JSON Property | Type | Default | Description |
|---------------|------|---------|-------------|
| `FormatMarkupExtension` | `bool` | `true` | 🖊️ Format and indent markup extension attributes |
| `NoNewLineMarkupExtensions` | `string` | `"x:Bind, Binding"` | 🚫 Comma-separated markup extensions that should stay on a single line |

### 📐 Thickness

| JSON Property | Type | Default | Description |
|---------------|------|---------|-------------|
| `ThicknessSeparator` | `enum` | `Comma` | ✏️ Separator for thickness values: `None` (0), `Space` (1), or `Comma` (2) |
| `ThicknessAttributes` | `string` | `"Margin, Padding, BorderThickness, ThumbnailClipMargin"` | 📋 Comma-separated attribute names treated as thickness values |

### 🛠️ Miscellaneous

| JSON Property | Type | Default | Description |
|---------------|------|---------|-------------|
| `CommentPadding` | `int` | `2` | 💬 Number of spaces inserted at the start and end of XML comments |
| `LineEnding` | `enum` | `Auto` | 🔚 Line ending style: `Auto` (keep the file's own), `LF`, or `CRLF`. Set from `end_of_line` in `.editorconfig`. ⚠️ *Not part of `Settings.XamlStyler`* |
| `SuppressProcessing` | `bool` | `false` | 🚫 When `true`, the styler will skip all processing and return the input unchanged |

---

## 📸 Before & After Examples

### 🏷️ Attribute Formatting (Single Line → Multi-Line)

**Before** ❌
```xml
<Button Content="Click Me" Width="100" Height="30" Margin="5,10,5,10" HorizontalAlignment="Center" VerticalAlignment="Top" Background="Blue" Foreground="White" />
```

**After** ✅ *(with `AttributesTolerance: 2`)*
```xml
<Button Content="Click Me"
        Width="100"
        Height="30"
        Margin="5,10,5,10"
        HorizontalAlignment="Center"
        VerticalAlignment="Top"
        Background="Blue"
        Foreground="White" />
```

> 🎯 Attributes exceeding the tolerance threshold are wrapped onto separate lines for readability!

---

### 🔄 Attribute Reordering

**Before** ❌
```xml
<TextBlock Foreground="Red"
           x:Name="myText"
           Text="Hello"
           Grid.Row="1"
           Grid.Column="0"
           xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
           Width="200"
           Margin="10" />
```

**After** ✅ *(with `EnableAttributeReordering: true`)*
```xml
<TextBlock xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
           x:Name="myText"
           Grid.Row="1"
           Grid.Column="0"
           Width="200"
           Margin="10"
           Foreground="Red"
           Text="Hello" />
```

> 🔀 Attributes are reordered according to the rule groups: namespaces first, then identifiers, layout properties, sizing, spacing, and finally everything else — alphabetically within each group!

---

### ✂️ Self-Closing Elements

**Before** ❌
```xml
<Border BorderBrush="Gray" BorderThickness="1">
</Border>

<Image Source="logo.png"></Image>
```

**After** ✅ *(with `RemoveEndingTagOfEmptyElement: true` and `SpaceBeforeClosingSlash: true`)*
```xml
<Border BorderBrush="Gray"
        BorderThickness="1" />

<Image Source="logo.png" />
```

> 🪄 Empty elements are automatically converted to self-closing tags — cleaner and more concise!

---

### 💬 Comment Padding

**Before** ❌
```xml
<!--This is a comment-->
<!--   Inconsistent spacing    -->
```

**After** ✅ *(with `CommentPadding: 2`)*
```xml
<!--  This is a comment  -->
<!--  Inconsistent spacing  -->
```

> 📏 Comments get consistent padding with the configured number of spaces on each side!

---

## 🆚 Differences from Upstream Xavalon/XamlStyler

| Feature | Xavalon/XamlStyler | Atc.XamlToolkit.XamlStyler |
|---------|---------------------|----------------------------|
| 📦 **Dependencies** | Irony, Newtonsoft.Json | None |
| ⚙️ **Configuration** | `Settings.XamlStyler` | Same file and keys, with comments and trailing commas allowed |
| 🔍 **Settings search** | Extension: up to the solution folder. Console: up to a `.vs` folder | Up to the solution or repository folder |
| 📝 **Byte order mark** | Console writes one to every file it changes | Kept, unless `charset` in `.editorconfig` says otherwise |
| 🔚 **Line endings** | Platform default | Kept, unless `end_of_line` says otherwise |
| ✅ **Check mode exit codes** | `-p` exits 1 for "would change" and for errors | 0 clean · 1 would change · 2 error |
| 🐛 **Content loss** | Some inputs lose or corrupt content | Fixed, and guarded by the content guard |

### 🤝 Working alongside the Visual Studio extension

- Both read the same `Settings.XamlStyler`; commit one at the solution root.
- With the same settings, the formatted text is the same. On atc-wpf (565 files) every file matched
  XamlStyler.Console 3.2501.8; the only differences were the byte order mark and the final newline,
  where this tool follows `.editorconfig`.
- Every atc-wpf file is stable after one pass, so the text of a file formatted on save in Visual
  Studio passes `check`.
- XamlStyler.Console writes a byte order mark to every file it changes. The extension did not, in a
  test with `charset = utf-8`: the file it saved passed `check` unchanged.
- Where upstream loses content (fixed here), the two can disagree on that file.

---

## 💻 CLI Usage

### Install the Tool 📥

```bash
dotnet tool install -g atc-auto-formatter
```

### Format and Check 🎨

```bash
# 🔄 Format all XAML files under the current folder
atc-auto-formatter format --only xaml

# 🔍 Report files that need formatting; exit code 1 if any, 2 on an error
atc-auto-formatter check --only xaml

# 📂 A folder, a project or single files
atc-auto-formatter format src/MyApp/Views/MainWindow.xaml src/MyApp/App.xaml

# 🎯 Only some files
atc-auto-formatter format --only xaml --include "*View.xaml" --exclude Generated
```

### For Coding Agents 🤖

```bash
# JSON result on standard output: counts, and every changed or failed file with line and column
atc-auto-formatter format src/MyApp --only xaml --json

# Format text without touching the file: the settings of that path are used
cat Views/MainView.xaml | atc-auto-formatter format --stdin Views/MainView.xaml
```

```json
{
  "command": "check",
  "files": 2,
  "changed": 1,
  "errors": 1,
  "formatters": { "xaml": { "files": 2, "changed": 1, "errors": 1 } },
  "results": [
    { "path": "C:\\Repo\\Views\\Broken.xaml", "formatter": "xaml", "status": "error", "written": false, "message": "Invalid XAML: ...", "line": 3, "column": 3 },
    { "path": "C:\\Repo\\Views\\MainWindow.xaml", "formatter": "xaml", "status": "changed", "written": false }
  ]
}
```

### Settings 🎛️

```bash
# Write Settings.XamlStyler at the solution or repository root (refuses to replace one without --force)
atc-auto-formatter xaml-settings create

# Show the settings a file is formatted with, and where each value comes from
atc-auto-formatter xaml-settings show src/MyApp/Views/MainWindow.xaml
```

---

## 📚 Library Usage

### Using the FormatterEngine 🏗️

```csharp
using Atc.AutoFormatter;
using Atc.AutoFormatter.Formatters;
using Atc.AutoFormatter.Options;

var engine = new FormatterEngine(new FormatterOptions { Formatters = [FormatterNames.Xaml] });

// write: false is check mode
var run = engine.Run(["/path/to/your/project"], write: true);

Console.WriteLine($"{run.ChangedCount} of {run.FileCount} file(s) formatted, {run.ErrorCount} error(s).");
```

### Using the Engine API Directly 🎯

`Atc.XamlToolkit.XamlStyler.Processing` holds the pieces the CLI is built on:

```csharp
using Atc.XamlToolkit.XamlStyler.Processing;

var formatter = new XamlFileFormatter(new XamlStylerSettingsResolver());

// Settings.XamlStyler + .editorconfig, content guard, safe write
var result = formatter.FormatFile("/path/to/MainWindow.xaml", write: true);

if (result.Status == XamlFormatStatus.Error)
{
    Console.WriteLine($"{result.ErrorLine},{result.ErrorColumn}: {result.ErrorMessage}");
}
```

For a XAML string only, `new XamlStylerService(options).StyleDocument(xaml)` is still available.

---

## 🔗 Related

- ✂️ [Trailing Newline Formatter](format-trailing-newline.md) — Final newlines as `.editorconfig` says
- 🏠 [Back to README](../README.md)