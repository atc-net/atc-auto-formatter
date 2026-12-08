namespace Atc.AutoFormatter;

/// <summary>
/// The results of a <see cref="FormatterEngine"/> run.
/// </summary>
public sealed class FormatRunResult
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FormatRunResult"/> class.
    /// </summary>
    /// <param name="results">One result per file and formatter, sorted by path.</param>
    /// <param name="fileCount">The number of files a formatter handled.</param>
    public FormatRunResult(
        IReadOnlyList<FileFormatResult> results,
        int fileCount)
    {
        Results = results;
        FileCount = fileCount;
    }

    /// <summary>
    /// Gets one result per file and formatter, sorted by path (ordinal) and then formatter.
    /// </summary>
    public IReadOnlyList<FileFormatResult> Results { get; }

    /// <summary>
    /// Gets the number of files a formatter handled.
    /// </summary>
    public int FileCount { get; }

    /// <summary>
    /// Gets the number of files that were changed, or would be in check mode.
    /// </summary>
    public int ChangedCount => CountFiles(FileFormatStatus.Changed);

    /// <summary>
    /// Gets the number of files, or paths, with an error.
    /// </summary>
    public int ErrorCount => CountFiles(FileFormatStatus.Error);

    /// <summary>
    /// Gets the formatted text, for a run of <see cref="FormatterEngine.FormatText"/> without errors.
    /// </summary>
    public string? Text { get; init; }

    private int CountFiles(FileFormatStatus status)
        => Results
            .Where(result => result.Status == status)
            .Select(result => result.FilePath)
            .Distinct(StringComparer.Ordinal)
            .Count();
}