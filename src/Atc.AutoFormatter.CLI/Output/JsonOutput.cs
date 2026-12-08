namespace Atc.AutoFormatter.CLI.Output;

/// <summary>
/// Writes a JSON document to standard output. In <c>--json</c> mode nothing else is written there,
/// so the output can be parsed as it is.
/// </summary>
internal static class JsonOutput
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static void Write<T>(T value)
    {
        System.Console.Out.WriteLine(JsonSerializer.Serialize(value, SerializerOptions));
        System.Console.Out.Flush();
    }
}