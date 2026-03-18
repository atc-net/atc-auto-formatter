namespace Atc.AutoFormatter.Tests.Formatters;

public sealed class XamlStylingFormatterTests : IDisposable
{
    private readonly string tempDir;
    private readonly XamlStylingFormatter sut;

    public XamlStylingFormatterTests()
    {
        tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(tempDir);

        sut = new XamlStylingFormatter(new FormatterOptions());
    }

    [Theory]
    [InlineData(".xaml")]
    [InlineData(".axaml")]
    public void CanProcess_SupportedExtension_ReturnsTrue(string extension)
    {
        // Act
        var result = sut.CanProcess(extension);

        // Assert
        result.Should().BeTrue();
    }

    [Theory]
    [InlineData(".cs")]
    [InlineData(".txt")]
    public void CanProcess_UnsupportedExtension_ReturnsFalse(string extension)
    {
        // Act
        var result = sut.CanProcess(extension);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void Process_FormatsXamlFile_ReturnsTrue()
    {
        // Arrange - unformatted XAML with poor attribute ordering
        var filePath = Path.Combine(tempDir, "test.xaml");
        var unformattedXaml = """
            <Window x:Class="MyApp.MainWindow" xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml" Title="MainWindow" Height="450" Width="800">
                <Grid>
                    <Button Content="Click me" Width="100" Height="30" Margin="10" HorizontalAlignment="Center" VerticalAlignment="Center" />
                </Grid>
            </Window>
            """;
        File.WriteAllText(filePath, unformattedXaml);

        // Act
        var result = sut.Process(filePath);

        // Assert
        result.Should().BeTrue();
        var content = File.ReadAllText(filePath);
        content.Should().NotBe(unformattedXaml);
    }

    [Fact]
    public void Process_AlreadyFormatted_ReturnsFalse()
    {
        // Arrange - format once to get canonical form
        var filePath = Path.Combine(tempDir, "formatted.xaml");
        var unformattedXaml = """
            <Window x:Class="MyApp.MainWindow" xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml" Title="MainWindow" Height="450" Width="800">
                <Grid>
                    <Button Content="Click me" />
                </Grid>
            </Window>
            """;
        File.WriteAllText(filePath, unformattedXaml);
        sut.Process(filePath);

        // Act - process again
        var result = sut.Process(filePath);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void Process_ForceUtf8Bom_AddsBomToFile()
    {
        // Arrange
        var options = new FormatterOptions { ForceUtf8Bom = true };
        var formatter = new XamlStylingFormatter(options);
        var filePath = Path.Combine(tempDir, "bom_test.xaml");
        var xaml = """
            <Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" Title="Test" Height="450" Width="800">
                <Grid />
            </Window>
            """;
        File.WriteAllBytes(filePath, new System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(xaml));

        // Act
        formatter.Process(filePath);

        // Assert — file must now start with BOM bytes
        var bytes = File.ReadAllBytes(filePath);
        bytes.Should().HaveCountGreaterThan(3);
        var hasBom = bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
        hasBom.Should().BeTrue("ForceUtf8Bom = true should add BOM to the output file");
    }

    public void Dispose()
    {
        if (Directory.Exists(tempDir))
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }
}