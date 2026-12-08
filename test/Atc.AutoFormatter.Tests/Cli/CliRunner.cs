namespace Atc.AutoFormatter.Tests.Cli;

/// <summary>
/// Runs the real <c>atc-auto-formatter</c> as a process, as a user or a coding agent would.
/// </summary>
internal static class CliRunner
{
    private static readonly string CliAssembly = Path.Combine(AppContext.BaseDirectory, "atc-auto-formatter.dll");

    public static async Task<CliResult> Run(
        string workingDirectory,
        string? standardInput,
        params string[] arguments)
    {
        var startInfo = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = workingDirectory,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
            StandardErrorEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
            UseShellExecute = false,
        };

        startInfo.ArgumentList.Add(CliAssembly);

        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        using var process = Process.Start(startInfo)!;
        var standardOutput = process.StandardOutput.ReadToEndAsync();
        var standardError = process.StandardError.ReadToEndAsync();

        if (standardInput is not null)
        {
            var bytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(standardInput);
            await process.StandardInput.BaseStream.WriteAsync(bytes);
        }

        process.StandardInput.Close();
        await process.WaitForExitAsync();

        return new CliResult(process.ExitCode, await standardOutput, await standardError);
    }
}