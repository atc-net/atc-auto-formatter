namespace Atc.AutoFormatter.CLI.Output;

internal sealed record SettingReport(
    string Key,
    JsonElement Value,
    string Source);