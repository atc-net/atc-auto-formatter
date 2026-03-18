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
    /// Gets or sets the optional path to a Settings.XamlStyler configuration file.
    /// If null, auto-discovery walks up the directory hierarchy from each file.
    /// </summary>
    public string? XamlStylerConfigPath { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to force UTF-8 BOM on formatted XAML files.
    /// When true, matches 3rd-party XamlStyler behavior. Default is false (preserves original BOM state).
    /// </summary>
    /// <remarks>
    /// The 3rd-party XamlStyler (Xavalon/XamlStyler) unconditionally adds a UTF-8 BOM to every file it writes.
    /// This is a known issue upstream. We default to <c>false</c> (preserve original BOM state) because that is
    /// the correct behavior. Once the upstream BOM bug is fixed and both tools agree on BOM handling, set this
    /// to <c>true</c> during the migration period to keep output identical and avoid BOM ping-pong in commits.
    /// </remarks>
    public bool ForceUtf8Bom { get; set; }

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