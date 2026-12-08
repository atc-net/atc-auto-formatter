namespace Atc.AutoFormatter.CLI.Commands.Settings;

public sealed class XamlSettingsCreateCommandSettings : BaseCommandSettings
{
    [CommandArgument(0, "[folder]")]
    [Description("The folder to write Settings.XamlStyler to. Defaults to the solution or repository folder above the current folder.")]
    public string? Folder { get; init; }

    [CommandOption(ArgumentCommandConstants.LongForce)]
    [Description("Replace an existing Settings.XamlStyler.")]
    public bool Force { get; init; }

    [CommandOption(ArgumentCommandConstants.LongNoEditorConfig)]
    [Description("Do not take IndentSize and IndentWithTabs from .editorconfig.")]
    public bool NoEditorConfig { get; init; }
}