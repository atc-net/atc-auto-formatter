namespace Atc.AutoFormatter.CLI.Output;

internal sealed record FileReport(
    string Path,
    string? Formatter,
    string Status,
    bool Written,
    string? Message,
    int? Line,
    int? Column,
    IReadOnlyList<string>? Warnings)
{
    public static FileReport Create(FileFormatResult result)
        => new(
            result.FilePath,
            result.Formatter,
            result.Status switch
            {
                FileFormatStatus.Changed => "changed",
                FileFormatStatus.Error => "error",
                _ => "unchanged",
            },
            result.Written,
            result.Message,
            result.Line,
            result.Column,
            result.Warnings.Count > 0 ? result.Warnings : null);
}