namespace Atc.AutoFormatter.Tests.Cli;

/// <summary>
/// Runs the CLI as a process: exit codes, what is written to disk, and that <c>--json</c> writes
/// nothing but the JSON document to standard output, so an agent can parse it.
/// </summary>
public sealed class ProgramProcessTests
{
    [Fact]
    public async Task NoArguments_ShowsTheCommands()
    {
        // Arrange
        using var workspace = new TestWorkspace();

        // Act
        var result = await CliRunner.Run(workspace.Root, standardInput: null);

        // Assert
        result.ExitCode.Should().Be(0, result.ToString());
        result.StandardOutput.Should().Contain("format").And.Contain("check").And.Contain("xaml-settings");
    }

    [Fact]
    public async Task RedirectedOutput_WritesNoBanner()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        workspace.WriteFile("src/MainWindow.xaml", XamlSamples.Unformatted);

        // Act
        var result = await CliRunner.Run(workspace.Root, standardInput: null, "check");

        // Assert
        result.StandardOutput.Should().NotContain("█").And.NotContain("Docs");
        result.StandardOutput.Should().NotMatchRegex("[⠀-⣿]");
    }

    [Fact]
    public async Task Check_UnformattedXaml_ExitsWithOneAndDoesNotWrite()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        workspace.WriteFile("src/MainWindow.xaml", XamlSamples.Unformatted);

        // Act
        var result = await CliRunner.Run(workspace.Root, standardInput: null, "check");

        // Assert
        result.ExitCode.Should().Be(1, result.ToString());
        workspace.ReadFile("src/MainWindow.xaml").Should().Be(XamlSamples.Unformatted);
    }

    [Fact]
    public async Task Format_ThenCheck_ExitsWithZero()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        workspace.WriteFile("src/MainWindow.xaml", XamlSamples.Unformatted);

        // Act
        var format = await CliRunner.Run(workspace.Root, standardInput: null, "format");
        var check = await CliRunner.Run(workspace.Root, standardInput: null, "check");

        // Assert
        format.ExitCode.Should().Be(0, format.ToString());
        workspace.ReadFile("src/MainWindow.xaml").Should().NotBe(XamlSamples.Unformatted);
        check.ExitCode.Should().Be(0, check.ToString());
    }

    [Fact]
    public async Task CheckJson_WritesOnlyTheJsonDocument()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        workspace.WriteFile("src/MainWindow.xaml", XamlSamples.Unformatted);

        // Act
        var result = await CliRunner.Run(workspace.Root, standardInput: null, "check", "--json");

        // Assert
        result.ExitCode.Should().Be(1, result.ToString());
        using var document = JsonDocument.Parse(result.StandardOutput);
        var root = document.RootElement;
        root.GetProperty("command").GetString().Should().Be("check");
        root.GetProperty("changed").GetInt32().Should().Be(1);
        var file = root.GetProperty("results").EnumerateArray().Should().ContainSingle().Subject;

        // The full path the CLI process sees, which need not be spelled as the test's temp path:
        // on macOS /var is a link to /private/var.
        var reportedPath = file.GetProperty("path").GetString()!;
        Path.IsPathFullyQualified(reportedPath).Should().BeTrue(reportedPath);
        reportedPath.Should().EndWith(Path.Combine("src", "MainWindow.xaml"));
        (await File.ReadAllTextAsync(reportedPath, TestContext.Current.CancellationToken))
            .Should().Be(XamlSamples.Unformatted);
        file.GetProperty("formatter").GetString().Should().Be("xaml");
        file.GetProperty("status").GetString().Should().Be("changed");
        file.GetProperty("written").GetBoolean().Should().BeFalse();
    }

    [Fact]
    public async Task CheckJson_InvalidXaml_ExitsWithOneAndReportsTheLine()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        workspace.WriteFile("Broken.xaml", XamlSamples.Invalid);

        // Act
        var result = await CliRunner.Run(workspace.Root, standardInput: null, "check", "--json");

        // Assert
        result.ExitCode.Should().Be(1, result.ToString());
        using var document = JsonDocument.Parse(result.StandardOutput);
        var file = document.RootElement.GetProperty("results").EnumerateArray().Should().ContainSingle().Subject;
        file.GetProperty("status").GetString().Should().Be("error");
        file.GetProperty("line").GetInt32().Should().Be(3);
    }

    [Fact]
    public async Task FormatStdin_WritesTheFormattedTextAndTouchesNoFile()
    {
        // Arrange
        using var workspace = new TestWorkspace();

        // Act
        var result = await CliRunner.Run(workspace.Root, XamlSamples.Unformatted, "format", "--stdin", "Views/MainWindow.xaml");

        // Assert
        result.ExitCode.Should().Be(0, result.ToString());
        result.StandardOutput.Should().StartWith("<Window").And.NotBe(XamlSamples.Unformatted);
        workspace.FileExists("Views/MainWindow.xaml").Should().BeFalse();
    }

    [Fact]
    public async Task Format_MissingPath_ExitsWithOne()
    {
        // Arrange
        using var workspace = new TestWorkspace();

        // Act
        var result = await CliRunner.Run(workspace.Root, standardInput: null, "format", "missing-folder");

        // Assert
        result.ExitCode.Should().Be(1, result.ToString());
    }

    [Fact]
    public async Task Check_UnknownFormatter_ExitsWithOne()
    {
        // Arrange
        using var workspace = new TestWorkspace();

        // Act
        var result = await CliRunner.Run(workspace.Root, standardInput: null, "check", "--only", "css");

        // Assert
        result.ExitCode.Should().Be(1, result.ToString());
        result.StandardOutput.Should().Contain("--only must be xaml or trailing-newline, not 'css'.");
    }

    [Fact]
    public async Task Format_UnknownOption_ExitsWithOneAndDoesNotWrite()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        workspace.WriteFile("src/MainWindow.xaml", XamlSamples.Unformatted);

        // Act
        var result = await CliRunner.Run(workspace.Root, standardInput: null, "format", "--dry-run");

        // Assert
        result.ExitCode.Should().Be(1, result.ToString());
        result.StandardOutput.Should().Contain("--dry-run");
        workspace.ReadFile("src/MainWindow.xaml").Should().Be(XamlSamples.Unformatted);
    }

    [Fact]
    public async Task Check_MissingConfigFile_NamesTheOption()
    {
        // Arrange
        using var workspace = new TestWorkspace();

        // Act
        var result = await CliRunner.Run(workspace.Root, standardInput: null, "check", "--config", "Missing.XamlStyler");

        // Assert
        result.ExitCode.Should().Be(1, result.ToString());
        result.StandardOutput.Should().Contain("--config 'Missing.XamlStyler' does not exist.");
    }

    [Theory]
    [InlineData("-v")]
    [InlineData("--version")]
    public async Task Version_WritesOnlyTheVersion(string option)
    {
        // Arrange
        using var workspace = new TestWorkspace();

        // Act
        var result = await CliRunner.Run(workspace.Root, standardInput: null, option);

        // Assert
        result.ExitCode.Should().Be(0, result.ToString());
        result.StandardOutput.Trim().Should().Be(Program.GetDisplayVersion());
    }

    [Fact]
    public async Task XamlSettingsCreate_TakesTheIndentationFromEditorConfig()
    {
        // Arrange
        using var workspace = new TestWorkspace("[*.xaml]\nindent_style = space\nindent_size = 2\n");

        // Act
        var result = await CliRunner.Run(workspace.Root, standardInput: null, "xaml-settings", "create");

        // Assert
        result.ExitCode.Should().Be(0, result.ToString());
        using var document = JsonDocument.Parse(workspace.ReadFile("Settings.XamlStyler"));
        document.RootElement.GetProperty("IndentSize").GetInt32().Should().Be(2);
        document.RootElement.GetProperty("IndentWithTabs").GetBoolean().Should().BeFalse();
    }

    [Fact]
    public async Task XamlSettingsCreate_AvaloniaRepository_TakesTheAxamlIndentation()
    {
        // Arrange
        using var workspace = new TestWorkspace("[*]\nindent_size = 4\n[*.axaml]\nindent_size = 2\n");
        workspace.WriteFile("src/Views/MainView.axaml", XamlSamples.Unformatted);

        // Act
        var result = await CliRunner.Run(workspace.Root, standardInput: null, "xaml-settings", "create");

        // Assert
        result.ExitCode.Should().Be(0, result.ToString());
        using var document = JsonDocument.Parse(workspace.ReadFile("Settings.XamlStyler"));
        document.RootElement.GetProperty("IndentSize").GetInt32().Should().Be(2);
    }

    [Fact]
    public async Task CheckJson_AxamlFile_IsFormatted()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        workspace.WriteFile("src/Views/MainView.axaml", XamlSamples.Unformatted);

        // Act
        var result = await CliRunner.Run(workspace.Root, standardInput: null, "check", "--json");

        // Assert
        result.ExitCode.Should().Be(1, result.ToString());
        using var document = JsonDocument.Parse(result.StandardOutput);
        var file = document.RootElement.GetProperty("results").EnumerateArray().Should().ContainSingle().Subject;
        file.GetProperty("path").GetString().Should().EndWith("MainView.axaml");
        file.GetProperty("formatter").GetString().Should().Be("xaml");
    }

    [Fact]
    public async Task XamlSettingsCreate_ExistingFile_IsOnlyReplacedWithForce()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        workspace.WriteFile("Settings.XamlStyler", "{}");

        // Act
        var withoutForce = await CliRunner.Run(workspace.Root, standardInput: null, "xaml-settings", "create");
        var unchanged = workspace.ReadFile("Settings.XamlStyler");
        var withForce = await CliRunner.Run(workspace.Root, standardInput: null, "xaml-settings", "create", "--force");

        // Assert
        withoutForce.ExitCode.Should().Be(1, withoutForce.ToString());
        unchanged.Should().Be("{}");
        withForce.ExitCode.Should().Be(0, withForce.ToString());
        workspace.ReadFile("Settings.XamlStyler").Should().Contain("\"IndentSize\"");
    }

    [Fact]
    public async Task XamlSettingsShowJson_TellsWhereEachValueComesFrom()
    {
        // Arrange
        using var workspace = new TestWorkspace("[*.xaml]\nindent_size = 2\n");
        workspace.WriteFile("Settings.XamlStyler", "{ \"AttributesTolerance\": 1 }");

        // Act
        var result = await CliRunner.Run(workspace.Root, standardInput: null, "xaml-settings", "show", "src/MainWindow.xaml", "--json");

        // Assert
        result.ExitCode.Should().Be(0, result.ToString());
        using var document = JsonDocument.Parse(result.StandardOutput);
        var settings = document.RootElement.GetProperty("settings").EnumerateArray().ToList();
        Source(settings, "AttributesTolerance").Should().StartWith("Settings.XamlStyler");
        Source(settings, "IndentSize").Should().StartWith(".editorconfig");
        Source(settings, "MaxAttributesPerLine").Should().Be("default");
    }

    private static string? Source(
        IEnumerable<JsonElement> settings,
        string key)
        => settings
            .Single(x => x.GetProperty("key").GetString() == key)
            .GetProperty("source")
            .GetString();
}