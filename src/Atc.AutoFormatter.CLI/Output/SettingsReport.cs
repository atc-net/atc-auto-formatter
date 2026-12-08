namespace Atc.AutoFormatter.CLI.Output;

/// <summary>
/// The result of <c>xaml-settings show</c>: every setting with its value and source.
/// </summary>
internal sealed record SettingsReport(
    string File,
    string? ConfigFile,
    string? ConfigFileError,
    IReadOnlyList<string> EditorConfigFiles,
    IReadOnlyList<SettingReport> Settings)
{
    private const string DefaultSource = "default";

    public static SettingsReport Create(
        string filePath,
        XamlStylerSettingsResolver resolver)
    {
        var settings = resolver.Resolve(filePath);

        var entries = new List<SettingReport>();

        using (var document = JsonDocument.Parse(XamlStylerConfigFile.CreateJson(settings.Options)))
        {
            foreach (var property in document.RootElement.EnumerateObject())
            {
                entries.Add(new SettingReport(property.Name, property.Value.Clone(), SourceOf(settings, property.Name)));
            }
        }

        entries.Add(CreateEntry(settings, "LineEnding", settings.Options.LineEnding.ToString()));
        entries.Add(CreateEntry(settings, "FinalNewline", settings.FinalNewline.ToString()));
        entries.Add(CreateEntry(settings, "Encoding", settings.Encoding.ToString()));

        return new SettingsReport(
            filePath,
            settings.ConfigFilePath,
            settings.ConfigFileError,
            settings.EditorConfig.SourceFiles,
            entries);
    }

    private static SettingReport CreateEntry(
        XamlStylerSettings settings,
        string key,
        string value)
        => new(key, JsonSerializer.SerializeToElement(value), SourceOf(settings, key));

    private static string SourceOf(
        XamlStylerSettings settings,
        string key)
        => settings.Sources.TryGetValue(key, out var source)
            ? source
            : DefaultSource;
}