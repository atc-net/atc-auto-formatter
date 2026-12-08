namespace Atc.AutoFormatter.CLI.Output;

/// <summary>
/// The <c>--json</c> result of <c>format</c> and <c>check</c>. <see cref="Results"/> lists only the
/// files that changed (or would), failed or have warnings; the counts cover every file.
/// </summary>
internal sealed record FormatReport(
    string Command,
    int Files,
    int Changed,
    int Errors,
    IReadOnlyDictionary<string, FormatterReport> Formatters,
    IReadOnlyList<FileReport> Results,
    string? Text)
{
    public static FormatReport Create(
        string command,
        FormatRunResult run,
        bool includeText = false)
    {
        var formatters = run.Results
            .Where(result => result.Formatter is not null)
            .GroupBy(result => result.Formatter!, StringComparer.Ordinal)
            .OrderBy(group => group.Key, StringComparer.Ordinal)
            .ToDictionary(
                group => group.Key,
                group => new FormatterReport(
                    group.Count(),
                    group.Count(result => result.Status == FileFormatStatus.Changed),
                    group.Count(result => result.Status == FileFormatStatus.Error)),
                StringComparer.Ordinal);

        var results = run.Results
            .Where(result => result.Status != FileFormatStatus.Unchanged || result.Warnings.Count > 0)
            .Select(FileReport.Create)
            .ToList();

        return new FormatReport(
            command,
            run.FileCount,
            run.ChangedCount,
            run.ErrorCount,
            formatters,
            results,
            includeText ? run.Text : null);
    }
}