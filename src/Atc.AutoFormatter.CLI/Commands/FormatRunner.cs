namespace Atc.AutoFormatter.CLI.Commands;

/// <summary>
/// Runs <c>format</c> (<c>write</c> on) and <c>check</c> (<c>write</c> off) and reports the result.
/// </summary>
internal static class FormatRunner
{
    public static int Run(
        FormatCommandSettings settings,
        bool write,
        ILogger logger)
    {
        var engine = new FormatterEngine(settings.ToFormatterOptions());
        var command = write ? "format" : "check";

        if (settings.StdinPath is not null)
        {
            return RunStandardInput(engine, settings, command, write);
        }

        var paths = settings.Paths is { Length: > 0 }
            ? settings.Paths
            : [Directory.GetCurrentDirectory()];

        var run = engine.Run(paths, write);

        if (settings.OutputJson)
        {
            JsonOutput.Write(FormatReport.Create(command, run));
        }
        else
        {
            WriteHumanReport(logger, run, write);
        }

        return GetExitCode(run, write);
    }

    private static int RunStandardInput(
        FormatterEngine engine,
        FormatCommandSettings settings,
        string command,
        bool write)
    {
        string text;

        using (var reader = new StreamReader(System.Console.OpenStandardInput(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), detectEncodingFromByteOrderMarks: true))
        {
            text = reader.ReadToEnd();
        }

        var run = engine.FormatText(text, settings.StdinPath!);

        if (settings.OutputJson)
        {
            JsonOutput.Write(FormatReport.Create(command, run, includeText: write));
        }
        else if (run.ErrorCount > 0)
        {
            foreach (var result in run.Results.Where(result => result.Status == FileFormatStatus.Error))
            {
                System.Console.Error.WriteLine($"{Location(result)}: {result.Message}");
            }
        }
        else if (write)
        {
            WriteStandardOutput(run.Text ?? text);
        }
        else if (run.ChangedCount > 0)
        {
            System.Console.Error.WriteLine($"{settings.StdinPath} needs formatting.");
        }

        return GetExitCode(run, write);
    }

    private static int GetExitCode(
        FormatRunResult run,
        bool write)
    {
        if (run.ErrorCount > 0)
        {
            return ExitCodes.Error;
        }

        return !write && run.ChangedCount > 0
            ? ExitCodes.ChangesFound
            : ExitCodes.Success;
    }

    private static void WriteHumanReport(
        ILogger logger,
        FormatRunResult run,
        bool write)
    {
        foreach (var result in run.Results)
        {
            var path = DisplayPath(result.FilePath);

            if (result.Status == FileFormatStatus.Changed)
            {
                if (write)
                {
                    Log.Formatted(logger, path, result.Formatter);
                }
                else
                {
                    Log.NeedsFormatting(logger, path, result.Formatter);
                }
            }
            else if (result.Status == FileFormatStatus.Error)
            {
                Log.FileError(logger, Location(result), result.Formatter ?? "-", result.Message);
            }

            foreach (var warning in result.Warnings)
            {
                Log.FileWarning(logger, path, result.Formatter, warning);
            }
        }

        if (write)
        {
            Log.FormatSummary(logger, run.FileCount, run.ChangedCount, run.ErrorCount);
        }
        else
        {
            Log.CheckSummary(logger, run.FileCount, run.ChangedCount, run.ErrorCount);
        }
    }

    private static string Location(FileFormatResult result)
    {
        var path = DisplayPath(result.FilePath);
        return result.Line is { } line
            ? $"{path}({line},{result.Column ?? 1})"
            : path;
    }

    private static string DisplayPath(string fullPath)
    {
        var relative = Path.GetRelativePath(Directory.GetCurrentDirectory(), fullPath);
        return relative.StartsWith("..", StringComparison.Ordinal) || Path.IsPathRooted(relative)
            ? fullPath
            : relative;
    }

    private static void WriteStandardOutput(string text)
    {
        using var stream = System.Console.OpenStandardOutput();
        stream.Write(new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(text));
        stream.Flush();
    }
}