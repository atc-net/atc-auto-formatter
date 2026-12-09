namespace Atc.AutoFormatter.Tests.Cli;

/// <summary>
/// When the start-up banner and update check are written: only to a terminal, and never for output
/// a program reads (<c>--json</c>, <c>--stdin</c>) or for the version.
/// </summary>
public sealed class ProgramTests
{
    [Theory]
    [InlineData]
    [InlineData("format")]
    [InlineData("check", "src")]
    [InlineData("-h")]
    [InlineData("xaml-settings", "show", "Views/MainView.xaml")]
    public void ShouldWriteStartupHeader_Terminal_IsTrue(params string[] args)
    {
        // Act
        var result = Program.ShouldWriteStartupHeader(args, isOutputRedirected: false);

        // Assert
        result.Should().BeTrue();
    }

    [Theory]
    [InlineData]
    [InlineData("format")]
    [InlineData("check", "src")]
    public void ShouldWriteStartupHeader_RedirectedOutput_IsFalse(
        params string[] args)
    {
        // Act
        var result = Program.ShouldWriteStartupHeader(args, isOutputRedirected: true);

        // Assert
        result.Should().BeFalse();
    }

    [Theory]
    [InlineData("check", "--json")]
    [InlineData("check", "src", "--json=true")]
    [InlineData("format", "--stdin", "Views/MainView.xaml")]
    [InlineData("format", "--stdin=Views/MainView.xaml")]
    [InlineData("-v")]
    [InlineData("--version")]
    public void ShouldWriteStartupHeader_MachineReadableOutputOrVersion_IsFalse(
        params string[] args)
    {
        // Act
        var result = Program.ShouldWriteStartupHeader(args, isOutputRedirected: false);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void CreateUpdateCheckOptions_UsesThePackageAndItsOptOutVariable()
    {
        // Act
        var options = Program.CreateUpdateCheckOptions();

        // Assert
        options.PackageId.Should().Be("atc-auto-formatter");
        options.OptOutEnvironmentVariable.Should().Be("ATC_AUTO_FORMATTER_NO_UPDATE_CHECK");
        options.CurrentVersion.Should().NotBeNull();
    }
}