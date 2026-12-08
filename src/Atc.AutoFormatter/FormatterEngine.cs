namespace Atc.AutoFormatter;

/// <summary>
/// Formats files and folders: walks folders, skips build output and filtered files, runs the
/// formatters for each file and collects the results. Nothing is thrown for a bad file; every
/// problem is a result.
/// </summary>
public sealed class FormatterEngine
{
    private static readonly StringComparison PathComparison = OperatingSystem.IsWindows()
        ? StringComparison.OrdinalIgnoreCase
        : StringComparison.Ordinal;

    private static readonly StringComparer PathComparer = OperatingSystem.IsWindows()
        ? StringComparer.OrdinalIgnoreCase
        : StringComparer.Ordinal;

    private readonly FileFormatterFactory formatterFactory;
    private readonly HashSet<string> excludedDirectories;
    private readonly Matcher? matcher;

    /// <summary>
    /// Initializes a new instance of the <see cref="FormatterEngine"/> class.
    /// </summary>
    /// <param name="options">The options.</param>
    /// <exception cref="ArgumentException">A formatter name in the options is unknown.</exception>
    public FormatterEngine(FormatterOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        formatterFactory = new FileFormatterFactory(options);
        excludedDirectories = new HashSet<string>(options.ExcludedDirectories, PathComparer);
        matcher = CreateMatcher(options);
    }

    /// <summary>
    /// Formats files and folders. A file named directly is always formatted; files found in a
    /// folder are filtered by the excluded folders and the include and exclude patterns.
    /// </summary>
    /// <param name="paths">Files and folders.</param>
    /// <param name="write"><see langword="true"/> to write formatted files; <see langword="false"/> to only report.</param>
    /// <returns>The results.</returns>
    public FormatRunResult Run(
        IEnumerable<string> paths,
        bool write)
    {
        ArgumentNullException.ThrowIfNull(paths);

        var results = new List<FileFormatResult>();
        var seen = new HashSet<string>(PathComparer);
        var fileCount = 0;

        foreach (var path in paths)
        {
            var fullPath = Path.GetFullPath(path);
            IEnumerable<string> files;

            if (File.Exists(fullPath))
            {
                files = [fullPath];
            }
            else if (Directory.Exists(fullPath))
            {
                files = EnumerateFolder(fullPath);
            }
            else
            {
                results.Add(FileFormatResult.Error(fullPath, formatter: null, "The path does not exist."));
                continue;
            }

            foreach (var file in files.Where(seen.Add))
            {
                fileCount += FormatFile(file, write, results) ? 1 : 0;
            }
        }

        return new FormatRunResult(Sort(results), fileCount);
    }

    /// <summary>
    /// Formats text as if it were the content of <paramref name="filePath"/>, which does not have
    /// to exist: every formatter for that file runs on the text in turn. Nothing is written.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <param name="filePath">The path the text belongs to; its settings are used.</param>
    /// <returns>The results, with the formatted text in <see cref="FormatRunResult.Text"/> unless there is an error.</returns>
    public FormatRunResult FormatText(
        string text,
        string filePath)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentException.ThrowIfNullOrEmpty(filePath);

        var fullPath = Path.GetFullPath(filePath);
        var extension = Path.GetExtension(fullPath);
        var formatters = formatterFactory.GetFormatters(extension);
        if (formatters.Count == 0)
        {
            var message = $"No formatter handles '{extension}' files.";
            return new FormatRunResult([FileFormatResult.Error(fullPath, formatter: null, message)], fileCount: 0);
        }

        var results = new List<FileFormatResult>();
        var current = text;

        foreach (var formatter in formatters)
        {
            var result = formatter.FormatText(current, fullPath);
            results.Add(result);

            if (result.Status == FileFormatStatus.Error)
            {
                return new FormatRunResult(results, fileCount: 1);
            }

            current = result.FormattedText ?? current;
        }

        return new FormatRunResult(results, fileCount: 1) { Text = current };
    }

    private bool FormatFile(
        string filePath,
        bool write,
        List<FileFormatResult> results)
    {
        var formatters = formatterFactory.GetFormatters(Path.GetExtension(filePath));
        foreach (var formatter in formatters)
        {
            results.Add(formatter.Process(filePath, write));
        }

        return formatters.Count > 0;
    }

    private IEnumerable<string> EnumerateFolder(string root)
    {
        var folderOptions = new EnumerationOptions
        {
            IgnoreInaccessible = true,
            AttributesToSkip = FileAttributes.ReparsePoint,
        };
        var fileOptions = new EnumerationOptions
        {
            IgnoreInaccessible = true,
            AttributesToSkip = FileAttributes.None,
        };

        var pending = new Stack<string>();
        pending.Push(root);

        while (pending.Count > 0)
        {
            var directory = pending.Pop();

            foreach (var file in Directory.EnumerateFiles(directory, "*", fileOptions).Where(file => IsIncluded(root, file)))
            {
                yield return file;
            }

            foreach (var subdirectory in Directory
                         .EnumerateDirectories(directory, "*", folderOptions)
                         .Where(subdirectory => !excludedDirectories.Contains(Path.GetFileName(subdirectory))))
            {
                pending.Push(subdirectory);
            }
        }
    }

    private bool IsIncluded(
        string root,
        string file)
        => matcher is null
           || matcher.Match(Path.GetRelativePath(root, file).Replace('\\', '/')).HasMatches;

    private static Matcher? CreateMatcher(FormatterOptions options)
    {
        if (options.IncludePatterns.Count == 0 && options.ExcludePatterns.Count == 0)
        {
            return null;
        }

        var result = new Matcher(PathComparison);

        if (options.IncludePatterns.Count == 0)
        {
            result.AddInclude("**/*");
        }

        foreach (var pattern in options.IncludePatterns.SelectMany(ExpandPattern))
        {
            result.AddInclude(pattern);
        }

        foreach (var pattern in options.ExcludePatterns.SelectMany(ExpandPattern))
        {
            result.AddExclude(pattern);
        }

        return result;
    }

    /// <summary>
    /// A pattern without a <c>/</c> matches in every subfolder, like in <c>.gitignore</c>; a
    /// leading <c>/</c> anchors it to the walked folder. A pattern also matches everything inside
    /// a folder it names.
    /// </summary>
    private static IEnumerable<string> ExpandPattern(string pattern)
    {
        var normalized = pattern.Trim().Replace('\\', '/').TrimEnd('/');
        if (normalized.StartsWith('/'))
        {
            normalized = normalized.TrimStart('/');
        }
        else if (!normalized.Contains('/', StringComparison.Ordinal))
        {
            normalized = "**/" + normalized;
        }

        yield return normalized;
        yield return normalized + "/**";
    }

    private static List<FileFormatResult> Sort(List<FileFormatResult> results)
        => results
            .OrderBy(result => result.FilePath, StringComparer.Ordinal)
            .ThenBy(result => result.Formatter, StringComparer.Ordinal)
            .ToList();
}