namespace Atc.AutoFormatter.Tests;

/// <summary>
/// A throw-away repository under the temp folder, deleted on dispose. It has a <c>.git</c> folder
/// and a <c>root = true</c> <c>.editorconfig</c>, so no settings outside the folder are read.
/// </summary>
internal sealed class TestWorkspace : IDisposable
{
    public const string AtcEditorConfig = "[*]\ninsert_final_newline = false\n";

    public TestWorkspace(string editorConfigBody = AtcEditorConfig)
    {
        Root = Path.Combine(
            Path.GetTempPath(),
            "atc-auto-formatter-tests",
            Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(Root, ".git"));

        // Written without a final newline, so the trailing-newline formatter leaves it alone.
        WriteFile(".editorconfig", ("root = true\n" + editorConfigBody).TrimEnd('\n'));
    }

    public string Root { get; }

    public string PathOf(string relativePath)
        => Path.Combine(Root, relativePath.Replace('/', Path.DirectorySeparatorChar));

    public string WriteFile(
        string relativePath,
        string content)
    {
        var path = PathOf(relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        return path;
    }

    public string ReadFile(string relativePath)
        => File.ReadAllText(PathOf(relativePath));

    public bool FileExists(string relativePath)
        => File.Exists(PathOf(relativePath));

    public void Dispose()
    {
        try
        {
            Directory.Delete(Root, recursive: true);
        }
        catch (IOException)
        {
            // Best effort: a locked file must not fail the test.
        }
        catch (UnauthorizedAccessException)
        {
            // Best effort: a locked file must not fail the test.
        }
    }
}