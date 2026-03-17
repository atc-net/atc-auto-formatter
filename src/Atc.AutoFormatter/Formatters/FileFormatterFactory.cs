namespace Atc.AutoFormatter.Formatters;

/// <summary>
/// Creates the appropriate set of formatters for a given file extension.
/// </summary>
public sealed class FileFormatterFactory
{
    private readonly IReadOnlyList<IFileFormatter> formatters;

    public FileFormatterFactory(FormatterOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        formatters =
        [
            new TrailingNewLineFormatter(options),
            new XamlStylingFormatter(options),
        ];
    }

    /// <summary>
    /// Gets all formatters that can process the given file extension.
    /// </summary>
    /// <param name="fileExtension">The file extension including the leading dot (e.g. ".cs").</param>
    /// <returns>
    /// A list of formatters that can process the given extension.
    /// </returns>
    public IReadOnlyList<IFileFormatter> GetFormatters(string fileExtension)
        => formatters
            .Where(f => f.CanProcess(fileExtension))
            .ToList();
}