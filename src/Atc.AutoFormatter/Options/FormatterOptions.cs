namespace Atc.AutoFormatter.Options;

public sealed class FormatterOptions
{
    /// <summary>
    /// File extensions to process for trailing newline removal.
    /// </summary>
    public IReadOnlyList<string> TrailingNewLineExtensions { get; set; } =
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
    ];

    /// <summary>
    /// File extensions to process for XAML styling.
    /// </summary>
    public IReadOnlyList<string> XamlStylingExtensions { get; set; } =
    [
        ".xaml",
        ".axaml",
    ];

    /// <summary>
    /// Directory names to exclude from recursive processing.
    /// </summary>
    public IReadOnlyList<string> ExcludedDirectories { get; set; } =
    [
        "bin",
        "obj",
        ".vs",
        ".git",
        "node_modules",
    ];
}