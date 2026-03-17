namespace Atc.AutoFormatter.Formatters;

/// <summary>
/// Removes trailing newline characters from files.
/// Fixes SA1518 violations when .editorconfig has insert_final_newline = false.
/// </summary>
public sealed class TrailingNewLineFormatter : IFileFormatter
{
    private readonly IReadOnlyList<string> supportedExtensions;

    public TrailingNewLineFormatter(FormatterOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        supportedExtensions = options.TrailingNewLineExtensions;
    }

    public string Name => "format-trailing-newline";

    public bool CanProcess(string fileExtension)
        => supportedExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase);

    public bool Process(string filePath)
    {
        ArgumentException.ThrowIfNullOrEmpty(filePath);

        var bytes = File.ReadAllBytes(filePath);

        if (bytes.Length == 0)
        {
            return false;
        }

        var trimmedLength = bytes.Length;

        while (trimmedLength > 0 &&
               bytes[trimmedLength - 1] is (byte)'\n' or (byte)'\r')
        {
            trimmedLength--;
        }

        if (trimmedLength == bytes.Length)
        {
            return false;
        }

        File.WriteAllBytes(filePath, bytes[..trimmedLength]);
        return true;
    }
}