namespace Atc.AutoFormatter.Formatters;

/// <summary>
/// A formatter for one kind of file.
/// </summary>
public interface IFileFormatter
{
    /// <summary>
    /// Gets the name of this formatter (see <see cref="FormatterNames"/>).
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Determines whether this formatter handles files with the given extension.
    /// </summary>
    /// <param name="fileExtension">The file extension including the leading dot (e.g. ".cs").</param>
    /// <returns><see langword="true"/> if this formatter handles the extension.</returns>
    bool CanProcess(string fileExtension);

    /// <summary>
    /// Formats a file. Errors are returned in the result, not thrown.
    /// </summary>
    /// <param name="filePath">The full path of the file.</param>
    /// <param name="write"><see langword="true"/> to write the formatted file; <see langword="false"/> to only report.</param>
    /// <returns>The result.</returns>
    FileFormatResult Process(
        string filePath,
        bool write);

    /// <summary>
    /// Formats text as if it were the content of <paramref name="filePath"/>, which does not have
    /// to exist. The settings for that path are used.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <param name="filePath">The path the text belongs to.</param>
    /// <returns>The result, with <see cref="FileFormatResult.FormattedText"/> unless it is an error.</returns>
    FileFormatResult FormatText(
        string text,
        string filePath);
}