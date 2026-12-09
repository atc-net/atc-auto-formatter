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
        => Program.ShouldWriteStartupHeader(args, isOutputRedirected: false).Should().BeTrue();

    [Theory]
    [InlineData]
    [InlineData("format")]
    [InlineData("check", "src")]
    public void ShouldWriteStartupHeader_RedirectedOutput_IsFalse(
        params string[] args)
        => Program.ShouldWriteStartupHeader(args, isOutputRedirected: true).Should().BeFalse();

    [Theory]
    [InlineData("check", "--json")]
    [InlineData("check", "src", "--json=true")]
    [InlineData("format", "--stdin", "Views/MainView.xaml")]
    [InlineData("format", "--stdin=Views/MainView.xaml")]
    [InlineData("-v")]
    [InlineData("--version")]
    public void ShouldWriteStartupHeader_MachineReadableOutputOrVersion_IsFalse(
        params string[] args)
        => Program.ShouldWriteStartupHeader(args, isOutputRedirected: false).Should().BeFalse();

    [Fact]
    public void CreateUpdateCheckOptions_UsesThePackageAndItsOptOutVariable()
    {
        var options = Program.CreateUpdateCheckOptions();

        options.PackageId.Should().Be("atc-auto-formatter");
        options.OptOutEnvironmentVariable.Should().Be("ATC_AUTO_FORMATTER_NO_UPDATE_CHECK");
        options.CurrentVersion.Should().NotBeNull();
    }
}