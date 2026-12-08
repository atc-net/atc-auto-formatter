namespace Atc.AutoFormatter.Tests.Cli;

internal sealed record CliResult(
    int ExitCode,
    string StandardOutput,
    string StandardError)
{
    public override string ToString()
        => $"exit {ExitCode}{Environment.NewLine}stdout:{Environment.NewLine}{StandardOutput}{Environment.NewLine}stderr:{Environment.NewLine}{StandardError}";
}