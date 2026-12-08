namespace Atc.AutoFormatter.Formatters;

/// <summary>
/// The outcome of formatting one file with one formatter.
/// </summary>
public enum FileFormatStatus
{
    /// <summary>
    /// The file is already formatted.
    /// </summary>
    Unchanged,

    /// <summary>
    /// The file was formatted, or would be in check mode.
    /// </summary>
    Changed,

    /// <summary>
    /// The file could not be formatted; it was not written.
    /// </summary>
    Error,
}