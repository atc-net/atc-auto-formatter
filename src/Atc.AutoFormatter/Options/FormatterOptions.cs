namespace Atc.AutoFormatter.Options;

/// <summary>
/// Which files are formatted, and how.
/// </summary>
public sealed class FormatterOptions
{
    /// <summary>
    /// Gets or sets the file extensions the trailing-newline formatter handles. XAML files are not
    /// in the list: the XAML formatter sets their final newline itself.
    /// </summary>
    public IReadOnlyList<string> TrailingNewLineExtensions { get; set; } =
    [
        ".cs",
        ".csproj",
        ".props",
        ".targets",
        ".editorconfig",
        ".slnx",
        ".sln",
        ".json",
    ];

    /// <summary>
    /// Gets or sets the file extensions the XAML formatter handles.
    /// </summary>
    public IReadOnlyList<string> XamlStylingExtensions { get; set; } =
    [
        ".xaml",
        ".axaml",
    ];

    /// <summary>
    /// Gets or sets the folder names that are skipped when a folder is walked.
    /// </summary>
    public IReadOnlyList<string> ExcludedDirectories { get; set; } =
    [
        "bin",
        "obj",
        ".vs",
        ".git",
        "node_modules",
        "TestResults",
    ];

    /// <summary>
    /// Gets or sets glob patterns a file in a walked folder must match, relative to that folder.
    /// A pattern without a <c>/</c> matches in every subfolder (<c>*View.xaml</c>); a pattern that
    /// names a folder matches everything in it. Empty: every file.
    /// </summary>
    public IReadOnlyList<string> IncludePatterns { get; set; } = [];

    /// <summary>
    /// Gets or sets glob patterns for files to skip in a walked folder, with the same rules as
    /// <see cref="IncludePatterns"/>.
    /// </summary>
    public IReadOnlyList<string> ExcludePatterns { get; set; } = [];

    /// <summary>
    /// Gets or sets the names of the formatters to run (see <see cref="FormatterNames"/>).
    /// Empty: all of them.
    /// </summary>
    public IReadOnlyList<string> Formatters { get; set; } = [];

    /// <summary>
    /// Gets or sets the <c>Settings.XamlStyler</c> file to use for every XAML file. When
    /// <see langword="null"/>, the nearest file is found by searching upwards from each XAML file.
    /// </summary>
    public string? XamlStylerConfigPath { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the search for <c>Settings.XamlStyler</c> goes on
    /// past the solution or repository folder.
    /// </summary>
    public bool SearchToDriveRoot { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether <c>.editorconfig</c> is read (indentation, line
    /// endings, final newline and charset).
    /// </summary>
    public bool UseEditorConfig { get; set; } = true;
}