namespace Atc.AutoFormatter.CLI.Output;

internal sealed record FormatterReport(
    int Files,
    int Changed,
    int Errors);