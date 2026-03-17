namespace Atc.AutoFormatter.Formatters;

/// <summary>
/// Applies XAML styling fixes to .xaml and .axaml files.
/// </summary>
public sealed class XamlStylingFormatter : IFileFormatter
{
    private readonly IReadOnlyList<string> supportedExtensions;

    public XamlStylingFormatter(FormatterOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        supportedExtensions = options.XamlStylingExtensions;
    }

    public string Name => "format-xaml-styling";

    public bool CanProcess(string fileExtension)
        => supportedExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase);

    public bool Process(string filePath)
    {
        ArgumentException.ThrowIfNullOrEmpty(filePath);

        // TODO: Implement XAML styling logic
        return false;
    }
}