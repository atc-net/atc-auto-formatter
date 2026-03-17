namespace Atc.AutoFormatter.Formatters;

/// <summary>
/// Defines a formatter that can process a single file.
/// </summary>
public interface IFileFormatter
{
    /// <summary>
    /// Gets the name of this formatter.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Determines whether this formatter can process the given file extension.
    /// </summary>
    /// <param name="fileExtension">The file extension including the leading dot (e.g. ".cs").</param>
    /// <returns>
    /// <c>true</c> if this formatter supports the extension; otherwise <c>false</c>.
    /// </returns>
    bool CanProcess(string fileExtension);

    /// <summary>
    /// Processes the specified file and returns whether any changes were made.
    /// </summary>
    /// <param name="filePath">The absolute path to the file.</param>
    /// <returns>
    /// <c>true</c> if the file was modified; otherwise <c>false</c>.
    /// </returns>
    bool Process(string filePath);
}