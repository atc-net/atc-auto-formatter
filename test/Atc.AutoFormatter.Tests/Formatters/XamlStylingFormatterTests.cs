namespace Atc.AutoFormatter.Tests.Formatters;

public sealed class XamlStylingFormatterTests
{
    [Theory]
    [InlineData(".xaml")]
    [InlineData(".axaml")]
    public void CanProcess_SupportedExtension_ReturnsTrue(string extension)
    {
        // Arrange
        var sut = new XamlStylingFormatter(new FormatterOptions());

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
        // Arrange
        var sut = new XamlStylingFormatter(new FormatterOptions());

        // Act
        var result = sut.CanProcess(extension);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void Process_UnformattedFile_IsChangedAndWritten()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        var path = workspace.WriteFile("MainWindow.xaml", XamlSamples.Unformatted);
        var sut = new XamlStylingFormatter(new FormatterOptions());

        // Act
        var result = sut.Process(path, write: true);

        // Assert
        result.Status.Should().Be(FileFormatStatus.Changed);
        result.Written.Should().BeTrue();
        result.Formatter.Should().Be("xaml");
        workspace.ReadFile("MainWindow.xaml").Should().NotBe(XamlSamples.Unformatted);
    }

    [Fact]
    public void Process_FormattedFile_IsUnchanged()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        var path = workspace.WriteFile("MainWindow.xaml", XamlSamples.Unformatted);
        var sut = new XamlStylingFormatter(new FormatterOptions());
        sut.Process(path, write: true);

        // Act
        var result = sut.Process(path, write: true);

        // Assert
        result.Status.Should().Be(FileFormatStatus.Unchanged);
        result.Written.Should().BeFalse();
    }

    [Fact]
    public void Process_CheckMode_ReportsTheChangeWithoutWriting()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        var path = workspace.WriteFile("MainWindow.xaml", XamlSamples.Unformatted);
        var sut = new XamlStylingFormatter(new FormatterOptions());

        // Act
        var result = sut.Process(path, write: false);

        // Assert
        result.Status.Should().Be(FileFormatStatus.Changed);
        result.Written.Should().BeFalse();
        workspace.ReadFile("MainWindow.xaml").Should().Be(XamlSamples.Unformatted);
    }

    [Fact]
    public void Process_InvalidXaml_ReportsAnErrorWithTheLine()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        var path = workspace.WriteFile("Broken.xaml", XamlSamples.Invalid);
        var sut = new XamlStylingFormatter(new FormatterOptions());

        // Act
        var result = sut.Process(path, write: true);

        // Assert
        result.Status.Should().Be(FileFormatStatus.Error);
        result.Line.Should().Be(3);
        result.Message.Should().Contain("Invalid XAML");
        workspace.ReadFile("Broken.xaml").Should().Be(XamlSamples.Invalid);
    }

    [Fact]
    public void Process_ConfigPathOption_UsesThatFile()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        var configPath = workspace.WriteFile("styles/Custom.XamlStyler", "{ \"IndentSize\": 2 }");
        var path = workspace.WriteFile("MainWindow.xaml", XamlSamples.Unformatted);
        var sut = new XamlStylingFormatter(new FormatterOptions { XamlStylerConfigPath = configPath });

        // Act
        sut.Process(path, write: true);

        // Assert
        workspace.ReadFile("MainWindow.xaml").Should().Contain("\n  <Grid>");
    }

    [Fact]
    public void Process_InvalidSettingsFile_ReportsAnErrorAndDoesNotWrite()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        workspace.WriteFile("Settings.XamlStyler", "{ not json");
        var path = workspace.WriteFile("MainWindow.xaml", XamlSamples.Unformatted);
        var sut = new XamlStylingFormatter(new FormatterOptions());

        // Act
        var result = sut.Process(path, write: true);

        // Assert
        result.Status.Should().Be(FileFormatStatus.Error);
        result.Message.Should().Contain("Settings.XamlStyler");
        workspace.ReadFile("MainWindow.xaml").Should().Be(XamlSamples.Unformatted);
    }

    [Fact]
    public void FormatText_ReturnsTheFormattedText()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        var sut = new XamlStylingFormatter(new FormatterOptions());

        // Act
        var result = sut.FormatText(XamlSamples.Unformatted, workspace.PathOf("Views/MainWindow.xaml"));

        // Assert
        result.Status.Should().Be(FileFormatStatus.Changed);
        result.FormattedText.Should().StartWith("<Window").And.NotBe(XamlSamples.Unformatted);
        workspace.FileExists("Views/MainWindow.xaml").Should().BeFalse();
    }
}