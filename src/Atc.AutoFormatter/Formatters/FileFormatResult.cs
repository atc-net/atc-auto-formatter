namespace Atc.AutoFormatter.Formatters;

/// <summary>
/// The result of formatting one file with one formatter.
/// </summary>
public sealed class FileFormatResult
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FileFormatResult"/> class.
    /// </summary>
    /// <param name="filePath">The full path of the file.</param>
    /// <param name="formatter">The formatter name, or <see langword="null"/> for a path that does not exist.</param>
    /// <param name="status">The outcome.</param>
    public FileFormatResult(
        string filePath,
        string? formatter,
        FileFormatStatus status)
    {
        FilePath = filePath;
        Formatter = formatter;
        Status = status;
    }

    /// <summary>
    /// Gets the full path of the file.
    /// </summary>
    public string FilePath { get; }

    /// <summary>
    /// Gets the formatter name (see <see cref="FormatterNames"/>).
    /// </summary>
    public string? Formatter { get; }

    /// <summary>
    /// Gets the outcome.
    /// </summary>
    public FileFormatStatus Status { get; }

    /// <summary>
    /// Gets a value indicating whether the file was written.
    /// </summary>
    public bool Written { get; init; }

    /// <summary>
    /// Gets the error message, when <see cref="Status"/> is <see cref="FileFormatStatus.Error"/>.
    /// </summary>
    public string? Message { get; init; }

    /// <summary>
    /// Gets the line of the error, when known.
    /// </summary>
    public int? Line { get; init; }

    /// <summary>
    /// Gets the column of the error, when known.
    /// </summary>
    public int? Column { get; init; }

    /// <summary>
    /// Gets warnings about a file that was formatted.
    /// </summary>
    public IReadOnlyList<string> Warnings { get; init; } = [];

    /// <summary>
    /// Gets the formatted text, for text formatted with <see cref="IFileFormatter.FormatText"/>.
    /// </summary>
    public string? FormattedText { get; init; }

    internal static FileFormatResult Unchanged(
        string filePath,
        string formatter)
        => new(filePath, formatter, FileFormatStatus.Unchanged);

    internal static FileFormatResult Error(
        string filePath,
        string? formatter,
        string message)
        => new(filePath, formatter, FileFormatStatus.Error) { Message = message };
}