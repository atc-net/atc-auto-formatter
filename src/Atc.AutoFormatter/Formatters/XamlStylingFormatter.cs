namespace Atc.AutoFormatter.Formatters;

/// <summary>
/// Applies XAML styling fixes to .xaml and .axaml files.
/// </summary>
public sealed class XamlStylingFormatter : IFileFormatter
{
    private readonly IReadOnlyList<string> supportedExtensions;
    private readonly string? configPath;
    private readonly bool forceUtf8Bom;

    public XamlStylingFormatter(FormatterOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        supportedExtensions = options.XamlStylingExtensions;
        configPath = options.XamlStylerConfigPath;
        forceUtf8Bom = options.ForceUtf8Bom;
    }

    public string Name => "format-xaml-styling";

    public bool CanProcess(string fileExtension)
        => supportedExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase);

    public bool Process(string filePath)
    {
        ArgumentException.ThrowIfNullOrEmpty(filePath);

        var effectiveConfigPath = configPath ?? XamlStylerOptions.FindConfigFile(filePath);
        var stylerOptions = effectiveConfigPath is not null
            ? new XamlStylerOptions(effectiveConfigPath)
            : new XamlStylerOptions();

        var service = new XamlStylerService(stylerOptions);
        return service.StyleFile(filePath, forceUtf8Bom);
    }
}