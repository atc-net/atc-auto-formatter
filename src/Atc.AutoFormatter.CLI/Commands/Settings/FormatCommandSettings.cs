namespace Atc.AutoFormatter.CLI.Commands.Settings;

/// <summary>
/// The settings of <c>format</c> and <c>check</c>.
/// </summary>
public sealed class FormatCommandSettings : BaseCommandSettings
{
    [CommandArgument(0, "[paths]")]
    [Description("Files and folders to format. Defaults to the current folder.")]
    public string[]? Paths { get; init; }

    [CommandOption(ArgumentCommandConstants.LongOnly + " <FORMATTER>")]
    [Description("Run only this formatter: xaml or trailing-newline. Can be repeated.")]
    public string[]? Only { get; init; }

    [CommandOption(ArgumentCommandConstants.LongInclude + " <GLOB>")]
    [Description("Only files matching this glob, relative to each folder. A glob without '/' matches in every subfolder. Can be repeated.")]
    public string[]? Include { get; init; }

    [CommandOption(ArgumentCommandConstants.LongExclude + " <GLOB>")]
    [Description("Skip files matching this glob, or everything in a folder it names. Can be repeated.")]
    public string[]? Exclude { get; init; }

    [CommandOption(ArgumentCommandConstants.LongConfig + " <FILE>")]
    [Description("Use this XAML Styler settings file for every XAML file, instead of the nearest Settings.XamlStyler.")]
    public string? ConfigPath { get; init; }

    [CommandOption(ArgumentCommandConstants.LongSearchToDriveRoot)]
    [Description("Search for Settings.XamlStyler past the solution or repository folder.")]
    public bool SearchToDriveRoot { get; init; }

    [CommandOption(ArgumentCommandConstants.LongNoEditorConfig)]
    [Description("Ignore .editorconfig.")]
    public bool NoEditorConfig { get; init; }

    [CommandOption(ArgumentCommandConstants.LongStdin + " <PATH>")]
    [Description("Read the text from standard input and format it as if it were this file. 'format' writes the result to standard output; no file is touched.")]
    public string? StdinPath { get; init; }

    [CommandOption(ArgumentCommandConstants.LongOutputJson)]
    [Description("Write only a JSON result to standard output.")]
    public bool OutputJson { get; init; }

    public override ValidationResult Validate()
    {
        var unknown = (Only ?? [])
            .Where(name => !FormatterNames.All.Contains(name, StringComparer.OrdinalIgnoreCase))
            .ToList();
        if (unknown.Count > 0)
        {
            return ValidationResult.Error(
                $"{ArgumentCommandConstants.LongOnly} must be {string.Join(" or ", FormatterNames.All)}, not '{string.Join("', '", unknown)}'.");
        }

        if (StdinPath is not null && Paths is { Length: > 0 })
        {
            return ValidationResult.Error($"{ArgumentCommandConstants.LongStdin} cannot be combined with paths.");
        }

        if (ConfigPath is not null && !File.Exists(ConfigPath))
        {
            return ValidationResult.Error($"{ArgumentCommandConstants.LongConfig} '{ConfigPath}' does not exist.");
        }

        return base.Validate();
    }

    public FormatterOptions ToFormatterOptions()
        => new()
        {
            Formatters = Only ?? [],
            IncludePatterns = Include ?? [],
            ExcludePatterns = Exclude ?? [],
            XamlStylerConfigPath = ConfigPath,
            SearchToDriveRoot = SearchToDriveRoot,
            UseEditorConfig = !NoEditorConfig,
        };
}