namespace Atc.AutoFormatter.CLI.Commands.Settings;

public sealed class FormatCommandSettings : BaseCommandSettings
{
    [CommandArgument(0, "[path]")]
    [Description("Path to a file or directory to format. Defaults to the current directory.")]
    public string? Path { get; init; }
}