namespace Atc.AutoFormatter.CLI.Commands.Settings;

public sealed class XamlSettingsShowCommandSettings : BaseCommandSettings
{
    [CommandArgument(0, "<file>")]
    [Description("The XAML file to show the settings for. It does not have to exist.")]
    public string File { get; init; } = string.Empty;

    [CommandOption(ArgumentCommandConstants.LongConfig + " <FILE>")]
    [Description("Use this XAML Styler settings file instead of the nearest Settings.XamlStyler.")]
    public string? ConfigPath { get; init; }

    [CommandOption(ArgumentCommandConstants.LongSearchToDriveRoot)]
    [Description("Search for Settings.XamlStyler past the solution or repository folder.")]
    public bool SearchToDriveRoot { get; init; }

    [CommandOption(ArgumentCommandConstants.LongNoEditorConfig)]
    [Description("Ignore .editorconfig.")]
    public bool NoEditorConfig { get; init; }

    [CommandOption(ArgumentCommandConstants.LongOutputJson)]
    [Description("Write only a JSON result to standard output.")]
    public bool OutputJson { get; init; }

    public override ValidationResult Validate()
        => ConfigPath is not null && !System.IO.File.Exists(ConfigPath)
            ? ValidationResult.Error($"{ArgumentCommandConstants.LongConfig} '{ConfigPath}' does not exist.")
            : base.Validate();
}