namespace Atc.AutoFormatter.CLI.Commands;

/// <summary>
/// The exit codes of every command.
/// </summary>
public static class ExitCodes
{
    /// <summary>
    /// Nothing to do, or everything was formatted.
    /// </summary>
    public const int Success = 0;

    /// <summary>
    /// <c>check</c> found files that need formatting.
    /// </summary>
    public const int ChangesFound = 1;

    /// <summary>
    /// An error: invalid XAML, an unreadable file, invalid settings or invalid arguments.
    /// </summary>
    public const int Error = 2;
}