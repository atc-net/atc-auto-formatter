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
| 📄 **System.Text.Json** | Configuration powered by `System.Text.Json` (not Newtonsoft) |
| 🆕 **LineEnding option** | Control output line endings (`Auto`, `LF`, `CRLF`) — not available upstream |
| 🆕 **File encoding preservation** | Detects and preserves original file encoding (BOM-aware) |
| 🐛 **Fixed upstream bugs** | Various bug fixes from the original Xavalon project |

---

## 📁 Supported File Extensions

| Extension | Platform | Example |
|-----------|----------|---------|
| 🎨 `.xaml` | WPF / UWP / MAUI | `MainWindow.xaml`, `App.xaml` |
| 🖌️ `.axaml` | Avalonia UI | `MainView.axaml`, `Styles.axaml` |

> 💡 Both `.xaml` and `.axaml` files also get trailing newline removal applied automatically (via the [Trailing Newline Formatter](format-trailing-newline.md)).

---

## 🔧 Configuration via `Settings.XamlStyler`

The XAML Styling Formatter is configured through a JSON file named **`Settings.XamlStyler`**. Place this file in your solution or project root directory.

### 📂 Config File Discovery

The formatter uses a **walk-up directory hierarchy** strategy to find your configuration:

```
📁 C:\Projects\MyApp\src\Views\MainWindow.xaml   ← File being formatted
   ⬆️ Looks for Settings.XamlStyler in:
   📁 C:\Projects\MyApp\src\Views\               ← Check here first
   📁 C:\Projects\MyApp\src\                     ← Then here
   📁 C:\Projects\MyApp\                         ← Then here ✅ Found!
   📁 C:\Projects\                               ← Would check here next
   📁 C:\                                        ← All the way to root
```

> 🎯 The first `Settings.XamlStyler` file found wins! This allows per-project overrides within a monorepo.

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

You can also explicitly set the config path via `FormatterOptions.XamlStylerConfigPath` to bypass auto-discovery. 🎛️

---

## 📊 Configuration Options

### 🔤 Indentation

| JSON Property | Type | Default | Description |
|---------------|------|---------|-------------|
| `IndentSize` | `int` | `4` | 📏 Number of spaces per indentation level |
| `IndentWithTabs` | `bool?` | `null` | ↔️ Use tabs instead of spaces for indentation. When `null`, uses spaces |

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
| `LineEnding` | `enum` | `Auto` | 🔚 Line ending style: `Auto` (system default), `LF`, or `CRLF`. ⚠️ *Not serialized to JSON — set via code only* |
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

This implementation is a **clean-room port** with several significant improvements over the original [Xavalon/XamlStyler](https://github.com/Xavalon/XamlStyler):

| Feature | Xavalon/XamlStyler | Atc.XamlToolkit.XamlStyler |
|---------|---------------------|----------------------------|
| 📦 **Irony Parser** | ✅ Required | ❌ Removed — zero dependency |
| 📦 **Newtonsoft.Json** | ✅ Required | ❌ Removed — uses `System.Text.Json` |
| 🎯 **Target Frameworks** | .NET Framework / netstandard | `netstandard2.0` + `net10.0` |
| ⚙️ **Configuration** | Newtonsoft.Json | `System.Text.Json` with comments & trailing commas support |
| 🔚 **LineEnding Option** | ❌ Not available | ✅ `Auto`, `LF`, `CRLF` |
| 📝 **File Encoding** | May alter encoding | ✅ Preserves original encoding (BOM-aware detection) |
| 🐛 **Bug Fixes** | Original bugs present | ✅ Various upstream bugs fixed |
| 📐 **Dependencies** | Multiple external packages | 🏆 Zero external dependencies |

### 🔑 Why Zero Dependencies Matters

- 🚀 **Faster builds** — No transitive dependency graph to resolve
- 🔒 **Fewer supply-chain risks** — No third-party packages to audit
- 📦 **Smaller deployment** — Leaner NuGet package footprint
- 🔄 **No version conflicts** — No Newtonsoft.Json version hell

---

## 💻 CLI Usage

### Install the Tool 📥

```bash
dotnet tool install -g atc-auto-formatter
```

### Format XAML Files 🎨

```bash
# 🔄 Format all XAML files in the current directory (recursively)
atc-auto-formatter format

# 🔄 Format all XAML files in a specific directory
atc-auto-formatter format /path/to/your/project

# 🔄 Format a single XAML file
atc-auto-formatter format /path/to/your/MainWindow.xaml
```

### Example Output 🖥️

```
Formatting: /path/to/your/project
  [format-xaml-styling] Fixed: /path/to/your/project/MainWindow.xaml
  [format-xaml-styling] Fixed: /path/to/your/project/App.xaml
  [format-trailing-newline] Fixed: /path/to/your/project/MainWindow.xaml
  [format-trailing-newline] Fixed: /path/to/your/project/App.xaml
Done. 2 file(s) modified.
```

> 💡 Notice both formatters run on XAML files — XAML styling first, then trailing newline removal!

---

## 📚 Library Usage

### Using the FormatterEngine 🏗️

```csharp
using Atc.AutoFormatter;
using Atc.AutoFormatter.Options;

// 🎛️ Configure options
var options = new FormatterOptions
{
    XamlStylingExtensions = [".xaml", ".axaml"],
    // 📂 Optional: explicitly set config path (bypasses auto-discovery)
    XamlStylerConfigPath = "/path/to/Settings.XamlStyler",
};

// 🚀 Create the engine and format
var engine = new FormatterEngine(options);
var modifiedCount = engine.Format("/path/to/your/project");

Console.WriteLine($"🎉 {modifiedCount} file(s) modified.");
```

### Using XamlStylerService Directly 🎯

For more control, you can use the `XamlStylerService` directly:

```csharp
using Atc.XamlToolkit.XamlStyler;
using Atc.XamlToolkit.XamlStyler.Options;

// 📋 Load options from a Settings.XamlStyler file
var stylerOptions = XamlStylerOptions.FromConfigFile("/path/to/Settings.XamlStyler");

// 🔧 Or create options programmatically
var customOptions = new XamlStylerOptions
{
    IndentSize = 2,
    AttributesTolerance = 3,
    KeepFirstAttributeOnSameLine = true,
    RemoveEndingTagOfEmptyElement = true,
    SpaceBeforeClosingSlash = true,
    EnableAttributeReordering = true,
    OrderAttributesByName = true,
    FormatMarkupExtension = true,
    CommentSpaces = 2,
};

// 🚀 Create the service
var service = new XamlStylerService(customOptions);

// 📝 Format a XAML string
string xamlInput = "<Button Content=\"Hello\" Width=\"100\" />";
string formatted = service.StyleDocument(xamlInput);

// 💾 Or format a file in-place (returns true if modified)
bool wasModified = service.StyleFile("/path/to/MainWindow.xaml");
```

### 🔍 Config File Auto-Discovery

```csharp
using Atc.XamlToolkit.XamlStyler.Options;

// 🔍 Find the nearest Settings.XamlStyler by walking up the directory tree
string? configPath = XamlStylerOptions.FindConfigFile("/path/to/your/file.xaml");

if (configPath is not null)
{
    Console.WriteLine($"📂 Found config at: {configPath}");
    var options = new XamlStylerOptions(configPath);
}
else
{
    Console.WriteLine("⚙️ No config found — using defaults.");
    var options = new XamlStylerOptions();
}
```

---

## 🔗 Related

- ✂️ [Trailing Newline Formatter](format-trailing-newline.md) — Remove trailing newlines from source files
- 🏠 [Back to README](../README.md)
