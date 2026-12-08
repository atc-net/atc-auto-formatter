namespace Atc.AutoFormatter.Tests.Formatters;

public sealed class TrailingNewLineFormatterTests
{
    [Theory]
    [InlineData(".cs")]
    [InlineData(".csproj")]
    [InlineData(".props")]
    [InlineData(".targets")]
    [InlineData(".editorconfig")]
    [InlineData(".slnx")]
    [InlineData(".sln")]
    [InlineData(".json")]
    public void CanProcess_SupportedExtension_ReturnsTrue(string extension)
    {
        // Arrange
        var sut = new TrailingNewLineFormatter(new FormatterOptions());

        // Act
        var result = sut.CanProcess(extension);

        // Assert
        result.Should().BeTrue();
    }

    [Theory]
    [InlineData(".xaml")]
    [InlineData(".axaml")]
    [InlineData(".txt")]
    [InlineData(".md")]
    public void CanProcess_OtherExtension_ReturnsFalse(string extension)
    {
        // Arrange
        var sut = new TrailingNewLineFormatter(new FormatterOptions());

        // Act
        var result = sut.CanProcess(extension);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void Process_FinalNewlineFalse_RemovesTheTrailingNewLines()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        var path = workspace.WriteFile("Program.cs", "class A\r\n{\r\n}\r\n\r\n");
        var sut = new TrailingNewLineFormatter(new FormatterOptions());

        // Act
        var result = sut.Process(path, write: true);

        // Assert
        result.Status.Should().Be(FileFormatStatus.Changed);
        result.Written.Should().BeTrue();
        workspace.ReadFile("Program.cs").Should().Be("class A\r\n{\r\n}");
    }

    [Fact]
    public void Process_FinalNewlineTrue_AddsOneNewLineWithTheLineEndingOfTheFile()
    {
        // Arrange
        using var workspace = new TestWorkspace("[*]\ninsert_final_newline = true\n");
        var path = workspace.WriteFile("Program.cs", "class A\r\n{\r\n}");
        var sut = new TrailingNewLineFormatter(new FormatterOptions());

        // Act
        var result = sut.Process(path, write: true);

        // Assert
        result.Status.Should().Be(FileFormatStatus.Changed);
        workspace.ReadFile("Program.cs").Should().Be("class A\r\n{\r\n}\r\n");
    }

    [Fact]
    public void Process_FinalNewlineNotSet_LeavesTheFileAlone()
    {
        // Arrange
        using var workspace = new TestWorkspace(editorConfigBody: string.Empty);
        var path = workspace.WriteFile("Program.cs", "class A {}\n\n");
        var sut = new TrailingNewLineFormatter(new FormatterOptions());

        // Act
        var result = sut.Process(path, write: true);

        // Assert
        result.Status.Should().Be(FileFormatStatus.Unchanged);
        workspace.ReadFile("Program.cs").Should().Be("class A {}\n\n");
    }

    [Fact]
    public void Process_EditorConfigDisabled_LeavesTheFileAlone()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        var path = workspace.WriteFile("Program.cs", "class A {}\n");
        var sut = new TrailingNewLineFormatter(new FormatterOptions { UseEditorConfig = false });

        // Act
        var result = sut.Process(path, write: true);

        // Assert
        result.Status.Should().Be(FileFormatStatus.Unchanged);
        workspace.ReadFile("Program.cs").Should().Be("class A {}\n");
    }

    [Fact]
    public void Process_CheckMode_ReportsTheChangeWithoutWriting()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        var path = workspace.WriteFile("Program.cs", "class A {}\n");
        var sut = new TrailingNewLineFormatter(new FormatterOptions());

        // Act
        var result = sut.Process(path, write: false);

        // Assert
        result.Status.Should().Be(FileFormatStatus.Changed);
        result.Written.Should().BeFalse();
        workspace.ReadFile("Program.cs").Should().Be("class A {}\n");
    }

    [Fact]
    public void Process_CleanFile_IsUnchanged()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        var path = workspace.WriteFile("Program.cs", "class A {}");
        var sut = new TrailingNewLineFormatter(new FormatterOptions());

        // Act
        var result = sut.Process(path, write: true);

        // Assert
        result.Status.Should().Be(FileFormatStatus.Unchanged);
        result.Written.Should().BeFalse();
    }

    [Fact]
    public void FormatText_FinalNewlineFalse_ReturnsTheTrimmedText()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        var sut = new TrailingNewLineFormatter(new FormatterOptions());

        // Act
        var result = sut.FormatText("{ }\n", workspace.PathOf("app.json"));

        // Assert
        result.Status.Should().Be(FileFormatStatus.Changed);
        result.FormattedText.Should().Be("{ }");
    }
}