namespace Atc.AutoFormatter.Tests.Formatters;

public sealed class TrailingNewLineFormatterTests : IDisposable
{
    private readonly string tempDir;
    private readonly TrailingNewLineFormatter sut;

    public TrailingNewLineFormatterTests()
    {
        tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(tempDir);

        sut = new TrailingNewLineFormatter(new FormatterOptions());
    }

    [Theory]
    [InlineData(".cs")]
    [InlineData(".xaml")]
    [InlineData(".axaml")]
    [InlineData(".csproj")]
    [InlineData(".props")]
    [InlineData(".targets")]
    [InlineData(".editorconfig")]
    [InlineData(".slnx")]
    [InlineData(".sln")]
    [InlineData(".json")]
    public void CanProcess_SupportedExtension_ReturnsTrue(string extension)
    {
        // Act
        var result = sut.CanProcess(extension);

        // Assert
        result.Should().BeTrue();
    }

    [Theory]
    [InlineData(".txt")]
    [InlineData(".md")]
    [InlineData(".dll")]
    public void CanProcess_UnsupportedExtension_ReturnsFalse(string extension)
    {
        // Act
        var result = sut.CanProcess(extension);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void Process_FileWithTrailingNewLine_RemovesItAndReturnsTrue()
    {
        // Arrange
        var filePath = Path.Combine(tempDir, "test.cs");
        File.WriteAllText(filePath, "class Foo { }\r\n\r\n");

        // Act
        var result = sut.Process(filePath);

        // Assert
        result.Should().BeTrue();
        var content = File.ReadAllBytes(filePath);
        content[^1].Should().NotBe((byte)'\n');
        content[^1].Should().NotBe((byte)'\r');
    }

    [Fact]
    public void Process_FileWithoutTrailingNewLine_ReturnsFalse()
    {
        // Arrange
        var filePath = Path.Combine(tempDir, "test.cs");
        File.WriteAllBytes(filePath, "class Foo { }"u8.ToArray());

        // Act
        var result = sut.Process(filePath);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void Process_EmptyFile_ReturnsFalse()
    {
        // Arrange
        var filePath = Path.Combine(tempDir, "empty.cs");
        File.WriteAllBytes(filePath, []);

        // Act
        var result = sut.Process(filePath);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void Process_FileWithMultipleTrailingNewLines_RemovesAll()
    {
        // Arrange
        var filePath = Path.Combine(tempDir, "test.cs");
        File.WriteAllText(filePath, "class Foo { }\n\n\n\n");

        // Act
        var result = sut.Process(filePath);

        // Assert
        result.Should().BeTrue();
        var content = File.ReadAllText(filePath);
        content.Should().Be("class Foo { }");
    }

    public void Dispose()
    {
        if (Directory.Exists(tempDir))
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }
}