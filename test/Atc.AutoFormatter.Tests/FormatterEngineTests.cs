namespace Atc.AutoFormatter.Tests;

public sealed class FormatterEngineTests
{
    [Fact]
    public void Run_Folder_SkipsBuildOutput()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        workspace.WriteFile("src/App.xaml", XamlSamples.Unformatted);
        workspace.WriteFile("src/bin/Debug/App.xaml", XamlSamples.Unformatted);
        workspace.WriteFile("src/obj/Generated.xaml", XamlSamples.Unformatted);
        var sut = new FormatterEngine(XamlOnly());

        // Act
        var run = sut.Run([workspace.Root], write: false);

        // Assert
        run.Results.Select(x => x.FilePath).Should().Equal(workspace.PathOf("src/App.xaml"));
    }

    [Fact]
    public void Run_Results_AreSortedByPath()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        workspace.WriteFile("b.xaml", XamlSamples.Unformatted);
        workspace.WriteFile("a/z.xaml", XamlSamples.Unformatted);
        workspace.WriteFile("a.xaml", XamlSamples.Unformatted);
        var sut = new FormatterEngine(XamlOnly());

        // Act
        var run = sut.Run([workspace.Root], write: false);

        // Assert
        run.Results.Select(x => x.FilePath).Should().Equal(
            workspace.PathOf("a.xaml"),
            workspace.PathOf("a/z.xaml"),
            workspace.PathOf("b.xaml"));
    }

    [Fact]
    public void Run_IncludePatternWithoutSlash_MatchesFilesInSubfolders()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        workspace.WriteFile("src/Views/MainView.xaml", XamlSamples.Unformatted);
        workspace.WriteFile("src/App.xaml", XamlSamples.Unformatted);
        var sut = new FormatterEngine(new FormatterOptions { IncludePatterns = ["*View.xaml"], Formatters = ["xaml"] });

        // Act
        var run = sut.Run([workspace.Root], write: false);

        // Assert
        run.Results.Select(x => x.FilePath).Should().Equal(workspace.PathOf("src/Views/MainView.xaml"));
    }

    [Fact]
    public void Run_ExcludeFolderName_SkipsTheFolder()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        workspace.WriteFile("src/Generated/Theme.xaml", XamlSamples.Unformatted);
        workspace.WriteFile("src/App.xaml", XamlSamples.Unformatted);
        var sut = new FormatterEngine(new FormatterOptions { ExcludePatterns = ["Generated"], Formatters = ["xaml"] });

        // Act
        var run = sut.Run([workspace.Root], write: false);

        // Assert
        run.Results.Select(x => x.FilePath).Should().Equal(workspace.PathOf("src/App.xaml"));
    }

    [Fact]
    public void Run_OnlyXaml_LeavesOtherFilesAlone()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        workspace.WriteFile("src/App.xaml", XamlSamples.Unformatted);
        workspace.WriteFile("src/App.cs", "class App {}\n");
        var sut = new FormatterEngine(new FormatterOptions { Formatters = ["xaml"] });

        // Act
        var run = sut.Run([workspace.Root], write: true);

        // Assert
        run.Results.Should().ContainSingle().Which.Formatter.Should().Be("xaml");
        workspace.ReadFile("src/App.cs").Should().Be("class App {}\n");
    }

    [Fact]
    public void Run_ExplicitFile_IsProcessedEvenInAnExcludedFolder()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        var path = workspace.WriteFile("bin/App.xaml", XamlSamples.Unformatted);
        var sut = new FormatterEngine(new FormatterOptions());

        // Act
        var run = sut.Run([path], write: false);

        // Assert
        run.Results.Should().ContainSingle().Which.Status.Should().Be(FileFormatStatus.Changed);
    }

    [Fact]
    public void Run_MissingPath_ReportsAnError()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        var sut = new FormatterEngine(new FormatterOptions());

        // Act
        var run = sut.Run([workspace.PathOf("missing")], write: false);

        // Assert
        run.ErrorCount.Should().Be(1);
        run.Results.Should().ContainSingle().Which.Message.Should().Contain("does not exist");
    }

    [Fact]
    public void Run_CheckMode_CountsWithoutWriting()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        workspace.WriteFile("Unformatted.xaml", XamlSamples.Unformatted);
        workspace.WriteFile("Broken.xaml", XamlSamples.Invalid);
        workspace.WriteFile("App.cs", "class App {}");
        var sut = new FormatterEngine(new FormatterOptions());

        // Act
        var run = sut.Run([workspace.Root], write: false);

        // Assert
        run.FileCount.Should().Be(4, "the workspace's .editorconfig is checked too");
        run.ChangedCount.Should().Be(1);
        run.ErrorCount.Should().Be(1);
        workspace.ReadFile("Unformatted.xaml").Should().Be(XamlSamples.Unformatted);
    }

    [Fact]
    public void Run_OverlappingPaths_ProcessEachFileOnce()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        var path = workspace.WriteFile("src/App.xaml", XamlSamples.Unformatted);
        var sut = new FormatterEngine(XamlOnly());

        // Act
        var run = sut.Run([workspace.Root, path], write: false);

        // Assert
        run.Results.Should().ContainSingle();
    }

    [Fact]
    public void FormatText_Xaml_ReturnsTheFormattedText()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        var sut = new FormatterEngine(new FormatterOptions());

        // Act
        var run = sut.FormatText(XamlSamples.Unformatted, workspace.PathOf("MainWindow.xaml"));

        // Assert
        run.ChangedCount.Should().Be(1);
        run.Text.Should().StartWith("<Window").And.NotBe(XamlSamples.Unformatted);
    }

    [Fact]
    public void FormatText_UnknownExtension_ReportsAnError()
    {
        // Arrange
        using var workspace = new TestWorkspace();
        var sut = new FormatterEngine(new FormatterOptions());

        // Act
        var run = sut.FormatText("text", workspace.PathOf("notes.txt"));

        // Assert
        run.ErrorCount.Should().Be(1);
        run.Text.Should().BeNull();
    }

    private static FormatterOptions XamlOnly()
        => new() { Formatters = ["xaml"] };
}