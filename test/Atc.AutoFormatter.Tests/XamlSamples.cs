namespace Atc.AutoFormatter.Tests;

/// <summary>
/// XAML used by the tests. Line feeds are explicit, so the tests do not depend on how git checked
/// out this file.
/// </summary>
internal static class XamlSamples
{
    public const string Unformatted =
        "<Window x:Class=\"MyApp.MainWindow\" xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\" Title=\"MainWindow\" Height=\"450\" Width=\"800\">\n" +
        "    <Grid>\n" +
        "        <Button Content=\"Click me\" Width=\"100\" Height=\"30\" Margin=\"10\" HorizontalAlignment=\"Center\" VerticalAlignment=\"Center\" />\n" +
        "    </Grid>\n" +
        "</Window>";

    /// <summary>
    /// Invalid XAML: the <c>Grid</c> element is never closed, so the error is on line 3.
    /// </summary>
    public const string Invalid =
        "<Window xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\">\n" +
        "    <Grid>\n" +
        "</Window>";
}