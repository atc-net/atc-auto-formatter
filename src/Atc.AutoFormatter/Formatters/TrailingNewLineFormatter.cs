namespace Atc.AutoFormatter.Formatters;

/// <summary>
/// Adds or removes the final newline as <c>insert_final_newline</c> in <c>.editorconfig</c> says:
/// <c>false</c> removes every trailing line break (fixes SA1518), <c>true</c> makes sure the file
/// ends with one, using the line ending the file already has. When the property is not set, or
/// <c>.editorconfig</c> is not read, the file is left alone.
/// </summary>
public sealed class TrailingNewLineFormatter : IFileFormatter
{
    private readonly IReadOnlyList<string> supportedExtensions;
    private readonly EditorConfigResolver? editorConfigResolver;

    public TrailingNewLineFormatter(FormatterOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        supportedExtensions = options.TrailingNewLineExtensions;
        editorConfigResolver = options.UseEditorConfig
            ? new EditorConfigResolver()
            : null;
    }

    public string Name => FormatterNames.TrailingNewline;

    public bool CanProcess(string fileExtension)
        => supportedExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase);

    public FileFormatResult Process(
        string filePath,
        bool write)
    {
        ArgumentException.ThrowIfNullOrEmpty(filePath);

        try
        {
            var properties = ResolveProperties(filePath);
            if (properties.InsertFinalNewline is not { } insertFinalNewline)
            {
                return FileFormatResult.Unchanged(filePath, Name);
            }

            var bytes = File.ReadAllBytes(filePath);
            var fixedBytes = Fix(bytes, insertFinalNewline, properties.EndOfLine);
            if (fixedBytes is null)
            {
                return FileFormatResult.Unchanged(filePath, Name);
            }

            if (write)
            {
                File.WriteAllBytes(filePath, fixedBytes);
            }

            return new FileFormatResult(filePath, Name, FileFormatStatus.Changed) { Written = write };
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return FileFormatResult.Error(filePath, Name, ex.Message);
        }
    }

    public FileFormatResult FormatText(
        string text,
        string filePath)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentException.ThrowIfNullOrEmpty(filePath);

        var properties = ResolveProperties(filePath);
        var fixedText = properties.InsertFinalNewline is { } insertFinalNewline
            ? Fix(text, insertFinalNewline, properties.EndOfLine)
            : null;

        return new FileFormatResult(
            filePath,
            Name,
            fixedText is null ? FileFormatStatus.Unchanged : FileFormatStatus.Changed)
        {
            FormattedText = fixedText ?? text,
        };
    }

    private EditorConfigProperties ResolveProperties(string filePath)
        => editorConfigResolver?.Resolve(filePath) ?? EditorConfigProperties.Empty;

    private static byte[]? Fix(
        byte[] bytes,
        bool insertFinalNewline,
        string? endOfLine)
    {
        var text = Encoding.Latin1.GetString(bytes);
        var fixedText = Fix(text, insertFinalNewline, endOfLine);
        return fixedText is null
            ? null
            : Encoding.Latin1.GetBytes(fixedText);
    }

    private static string? Fix(
        string text,
        bool insertFinalNewline,
        string? endOfLine)
    {
        if (text.Length == 0)
        {
            return null;
        }

        if (!insertFinalNewline)
        {
            var trimmed = text.TrimEnd('\r', '\n');
            return trimmed.Length == text.Length
                ? null
                : trimmed;
        }

        return text[^1] is '\n' or '\r'
            ? null
            : text + GetLineBreak(text, endOfLine);
    }

    private static string GetLineBreak(
        string text,
        string? endOfLine)
    {
        var firstLineFeed = text.IndexOf('\n', StringComparison.Ordinal);
        if (firstLineFeed >= 0)
        {
            return firstLineFeed > 0 && text[firstLineFeed - 1] == '\r'
                ? "\r\n"
                : "\n";
        }

        return endOfLine?.ToLowerInvariant() switch
        {
            "crlf" => "\r\n",
            "lf" => "\n",
            _ => Environment.NewLine,
        };
    }
}