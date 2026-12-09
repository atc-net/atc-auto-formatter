namespace Atc.AutoFormatter.CLI.Commands;

/// <summary>
/// Shows the XAML Styler settings a file is formatted with, and where each value comes from:
/// <c>Settings.XamlStyler</c>, <c>.editorconfig</c> or the default.
/// </summary>
public sealed class XamlSettingsShowCommand : AsyncCommand<XamlSettingsShowCommandSettings>
{
    private const int MaxValueLength = 60;

    public override Task<int> ExecuteAsync(
        CommandContext context,
        XamlSettingsShowCommandSettings settings,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(settings);

        var resolver = new XamlStylerSettingsResolver(
            new XamlStylerResolverOptions
            {
                ConfigFilePath = settings.ConfigPath is null ? null : Path.GetFullPath(settings.ConfigPath),
                SearchToDriveRoot = settings.SearchToDriveRoot,
                UseEditorConfig = !settings.NoEditorConfig,
            });

        var report = SettingsReport.Create(Path.GetFullPath(settings.File), resolver);

        if (settings.OutputJson)
        {
            JsonOutput.Write(report);
        }
        else
        {
            WriteTable(report);
        }

        return Task.FromResult(report.ConfigFileError is null ? ConsoleExitStatusCodes.Success : ConsoleExitStatusCodes.Failure);
    }

    private static void WriteTable(SettingsReport report)
    {
        AnsiConsole.WriteLine($"File:                {report.File}");
        AnsiConsole.WriteLine($"Settings.XamlStyler: {report.ConfigFile ?? "(none)"}");
        AnsiConsole.WriteLine($".editorconfig:       {(report.EditorConfigFiles.Count == 0 ? "(none)" : string.Join(", ", report.EditorConfigFiles))}");

        if (report.ConfigFileError is not null)
        {
            AnsiConsole.WriteLine($"Error:               {report.ConfigFileError}");
        }

        var table = new Table()
            .AddColumn("Setting")
            .AddColumn("Value")
            .AddColumn("Source");

        foreach (var setting in report.Settings)
        {
            table.AddRow(
                Markup.Escape(setting.Key),
                Markup.Escape(Shorten(setting.Value.ToString())),
                Markup.Escape(setting.Source));
        }

        AnsiConsole.Write(table);
    }

    private static string Shorten(string value)
        => value.Length <= MaxValueLength
            ? value
            : string.Concat(value.AsSpan(0, MaxValueLength - 3), "...");
}