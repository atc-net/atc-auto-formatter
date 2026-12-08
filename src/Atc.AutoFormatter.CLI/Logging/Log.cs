namespace Atc.AutoFormatter.CLI.Logging;

/// <summary>
/// The console messages of the commands.
/// </summary>
internal static partial class Log
{
    [LoggerMessage(EventId = 1, Level = LogLevel.Information, Message = "Formatted {Path} [{Formatter}]")]
    public static partial void Formatted(
        ILogger logger,
        string path,
        string? formatter);

    [LoggerMessage(EventId = 2, Level = LogLevel.Warning, Message = "Needs formatting: {Path} [{Formatter}]")]
    public static partial void NeedsFormatting(
        ILogger logger,
        string path,
        string? formatter);

    [LoggerMessage(EventId = 3, Level = LogLevel.Error, Message = "{Location} [{Formatter}]: {Message}")]
    public static partial void FileError(
        ILogger logger,
        string location,
        string formatter,
        string? message);

    [LoggerMessage(EventId = 4, Level = LogLevel.Warning, Message = "{Path} [{Formatter}]: {Warning}")]
    public static partial void FileWarning(
        ILogger logger,
        string path,
        string? formatter,
        string warning);

    [LoggerMessage(EventId = 5, Level = LogLevel.Information, Message = "Done: {FileCount} file(s), {ChangedCount} formatted, {ErrorCount} error(s).")]
    public static partial void FormatSummary(
        ILogger logger,
        int fileCount,
        int changedCount,
        int errorCount);

    [LoggerMessage(EventId = 6, Level = LogLevel.Information, Message = "Done: {FileCount} file(s) checked, {ChangedCount} need formatting, {ErrorCount} error(s).")]
    public static partial void CheckSummary(
        ILogger logger,
        int fileCount,
        int changedCount,
        int errorCount);

    [LoggerMessage(EventId = 7, Level = LogLevel.Information, Message = "Created {Path} (IndentSize {IndentSize}, IndentWithTabs {IndentWithTabs}).")]
    public static partial void SettingsFileCreated(
        ILogger logger,
        string path,
        int indentSize,
        bool indentWithTabs);

    [LoggerMessage(EventId = 8, Level = LogLevel.Error, Message = "{Path} already exists. Use --force to replace it.")]
    public static partial void SettingsFileExists(
        ILogger logger,
        string path);

    [LoggerMessage(EventId = 9, Level = LogLevel.Error, Message = "The folder {Path} does not exist.")]
    public static partial void FolderNotFound(
        ILogger logger,
        string path);

    [LoggerMessage(EventId = 10, Level = LogLevel.Warning, Message = ".editorconfig gives .xaml and .axaml files different indentation; Settings.XamlStyler holds the .xaml values. Check IndentSize and IndentWithTabs.")]
    public static partial void IndentationDiffers(ILogger logger);
}