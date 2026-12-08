namespace Atc.AutoFormatter.Formatters;

/// <summary>
/// The names of the formatters, as used on the command line and in results.
/// </summary>
public static class FormatterNames
{
    /// <summary>
    /// Formats <c>.xaml</c> and <c>.axaml</c> files with the XAML Styler engine.
    /// </summary>
    public const string Xaml = "xaml";

    /// <summary>
    /// Adds or removes the final newline as <c>insert_final_newline</c> in <c>.editorconfig</c> says.
    /// </summary>
    public const string TrailingNewline = "trailing-newline";

    /// <summary>
    /// Gets all formatter names.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Xaml, TrailingNewline];
}