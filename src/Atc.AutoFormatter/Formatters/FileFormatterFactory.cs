namespace Atc.AutoFormatter.Formatters;

/// <summary>
/// Creates the formatters selected in <see cref="FormatterOptions.Formatters"/> and picks the ones
/// for a file extension.
/// </summary>
public sealed class FileFormatterFactory
{
    private readonly IReadOnlyList<IFileFormatter> formatters;

    /// <summary>
    /// Initializes a new instance of the <see cref="FileFormatterFactory"/> class.
    /// </summary>
    /// <param name="options">The options.</param>
    /// <exception cref="ArgumentException">A name in <see cref="FormatterOptions.Formatters"/> is unknown.</exception>
    public FileFormatterFactory(FormatterOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var unknown = options.Formatters
            .Where(name => !FormatterNames.All.Contains(name, StringComparer.OrdinalIgnoreCase))
            .ToList();
        if (unknown.Count > 0)
        {
            throw new ArgumentException(
                $"Unknown formatter '{string.Join("', '", unknown)}'. The formatters are: {string.Join(", ", FormatterNames.All)}.",
                nameof(options));
        }

        IFileFormatter[] all =
        [
            new XamlStylingFormatter(options),
            new TrailingNewLineFormatter(options),
        ];

        formatters = options.Formatters.Count == 0
            ? all
            : all
                .Where(formatter => options.Formatters.Contains(formatter.Name, StringComparer.OrdinalIgnoreCase))
                .ToList();
    }

    /// <summary>
    /// Gets the formatters for a file extension.
    /// </summary>
    /// <param name="fileExtension">The file extension including the leading dot (e.g. ".cs").</param>
    /// <returns>The formatters, in the order they run.</returns>
    public IReadOnlyList<IFileFormatter> GetFormatters(string fileExtension)
        => formatters
            .Where(formatter => formatter.CanProcess(fileExtension))
            .ToList();
}