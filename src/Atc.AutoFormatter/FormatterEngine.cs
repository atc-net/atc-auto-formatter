namespace Atc.AutoFormatter;

/// <summary>
/// Orchestrates file formatting by walking directories and dispatching to formatters.
/// </summary>
public sealed class FormatterEngine
{
    private readonly FileFormatterFactory formatterFactory;
    private readonly FormatterOptions options;
    private readonly ILogger logger;

    public FormatterEngine(
        FormatterOptions options,
        ILogger<FormatterEngine>? logger = null)
    {
        ArgumentNullException.ThrowIfNull(options);

        this.options = options;
        this.logger = logger ?? NullLogger<FormatterEngine>.Instance;
        formatterFactory = new FileFormatterFactory(options);
    }

    /// <summary>
    /// Formats a single file or all files in a directory recursively.
    /// </summary>
    /// <param name="path">A file or directory path.</param>
    /// <returns>The number of files that were modified.</returns>
    public int Format(string path)
    {
        ArgumentException.ThrowIfNullOrEmpty(path);

        if (File.Exists(path))
        {
            return FormatFile(path) ? 1 : 0;
        }

        if (Directory.Exists(path))
        {
            return FormatDirectory(path);
        }

        throw new FileNotFoundException($"Path not found: {path}");
    }

    private int FormatDirectory(string directoryPath)
        => EnumerateFiles(directoryPath)
            .Count(file => FormatFile(file));

    private bool FormatFile(string filePath)
    {
        var extension = Path.GetExtension(filePath);
        var formatters = formatterFactory.GetFormatters(extension);

        if (formatters.Count == 0)
        {
            return false;
        }

        var modified = false;

        foreach (var formatter in formatters.Where(formatter => formatter.Process(filePath)))
        {
#pragma warning disable CA1848 // Use the LoggerMessage delegates
#pragma warning disable CA1873 // Evaluation of this argument may be expensive
            logger.LogInformation("  [{FormatterName}] Fixed: {FilePath}", formatter.Name, filePath);
#pragma warning restore CA1873
#pragma warning restore CA1848
            modified = true;
        }

        return modified;
    }

    private IEnumerable<string> EnumerateFiles(string directoryPath)
    {
        var excludedDirs = new HashSet<string>(options.ExcludedDirectories, StringComparer.OrdinalIgnoreCase);

        return Directory
            .EnumerateFiles(directoryPath, "*", SearchOption.AllDirectories)
            .Where(file =>
            {
                var relativePath = Path.GetRelativePath(directoryPath, file);
                var separators = new[] { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar };
                var parts = relativePath.Split(separators);

                return !parts.Any(part => excludedDirs.Contains(part));
            });
    }
}