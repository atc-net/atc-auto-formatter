namespace Atc.AutoFormatter.Formatters;

/// <summary>
/// Formats <c>.xaml</c> and <c>.axaml</c> files with <see cref="XamlFileFormatter"/>: settings
/// from the nearest <c>Settings.XamlStyler</c> and <c>.editorconfig</c>, the file's own line
/// endings and byte order mark kept unless <c>.editorconfig</c> says otherwise, a content guard,
/// and a write through a temporary file.
/// </summary>
public sealed class XamlStylingFormatter : IFileFormatter
{
    private readonly IReadOnlyList<string> supportedExtensions;
    private readonly XamlFileFormatter formatter;

    public XamlStylingFormatter(FormatterOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        supportedExtensions = options.XamlStylingExtensions;
        formatter = new XamlFileFormatter(
            new XamlStylerSettingsResolver(
                new XamlStylerResolverOptions
                {
                    ConfigFilePath = options.XamlStylerConfigPath is null
                        ? null
                        : Path.GetFullPath(options.XamlStylerConfigPath),
                    SearchToDriveRoot = options.SearchToDriveRoot,
                    UseEditorConfig = options.UseEditorConfig,
                }));
    }

    public string Name => FormatterNames.Xaml;

    public bool CanProcess(string fileExtension)
        => supportedExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase);

    public FileFormatResult Process(
        string filePath,
        bool write)
    {
        ArgumentException.ThrowIfNullOrEmpty(filePath);

        return ToResult(filePath, formatter.FormatFile(filePath, write), includeText: false);
    }

    public FileFormatResult FormatText(
        string text,
        string filePath)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentException.ThrowIfNullOrEmpty(filePath);

        var settings = formatter.Resolver.Resolve(filePath);
        return ToResult(filePath, formatter.FormatText(text, settings), includeText: true);
    }

    private FileFormatResult ToResult(
        string filePath,
        XamlFormatResult result,
        bool includeText)
    {
        var status = result.Status switch
        {
            XamlFormatStatus.Changed => FileFormatStatus.Changed,
            XamlFormatStatus.Error => FileFormatStatus.Error,
            _ => FileFormatStatus.Unchanged,
        };

        return new FileFormatResult(filePath, Name, status)
        {
            Written = result.Written,
            Message = result.ErrorMessage,
            Line = result.ErrorLine,
            Column = result.ErrorColumn,
            Warnings = result.Warnings,
            FormattedText = includeText && status != FileFormatStatus.Error
                ? result.FormattedText ?? result.OriginalText
                : null,
        };
    }
}