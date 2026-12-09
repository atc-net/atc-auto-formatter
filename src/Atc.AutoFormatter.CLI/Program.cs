namespace Atc.AutoFormatter.CLI;

public static class Program
{
    /// <summary>
    /// The NuGet package id of the tool, which the update check looks up.
    /// </summary>
    public const string PackageId = "atc-auto-formatter";

    /// <summary>
    /// The environment variable that turns the start-up update check off (<c>1</c> or <c>true</c>).
    /// </summary>
    public const string NoUpdateCheckVariable = "ATC_AUTO_FORMATTER_NO_UPDATE_CHECK";

    private const int RedirectedOutputWidth = 500;

    public static async Task<int> Main(string[] args)
    {
        ArgumentNullException.ThrowIfNull(args);

        var startupArgs = args;
        args = SetHelpArgumentIfNeeded(args);

        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .Build();

        var consoleLoggerConfiguration = new ConsoleLoggerConfiguration();
        configuration.GetSection("ConsoleLogger").Bind(consoleLoggerConfiguration);

        ProgramCsHelper.SetMinimumLogLevelIfNeeded(args, consoleLoggerConfiguration);

        // A redirected console (CI logs, coding agents) is treated as 80 columns wide, which wraps
        // file paths in the middle; one result per line is easier to read and to search.
        if (System.Console.IsOutputRedirected)
        {
            AnsiConsole.Profile.Width = RedirectedOutputWidth;
            consoleLoggerConfiguration.ConsoleConfiguration = console => console.Profile.Width = RedirectedOutputWidth;
        }

        if (ShouldWriteStartupHeader(startupArgs, System.Console.IsOutputRedirected))
        {
            await WriteStartupHeaderAsync(startupArgs);
        }

        var serviceCollection = ServiceCollectionFactory.Create(consoleLoggerConfiguration);

        var app = CommandAppFactory.CreateWithRootCommand<RootCommand>(serviceCollection);
        app.ConfigureCommands();

        // Spectre.Console.Cli returns -1 for invalid arguments, which a shell shows as 255 or 127
        var exitCode = await app.RunAsync(args);
        return exitCode < 0
            ? ConsoleExitStatusCodes.Failure
            : exitCode;
    }

    /// <summary>
    /// Tells whether the banner and the update check are written before the command runs. They are written
    /// only to a terminal: not when the output is redirected (a pipe, a CI log, a coding agent), not for
    /// <c>--json</c> and <c>--stdin</c>, whose output is read by a program, and not for <c>-v</c> or <c>--version</c>.
    /// </summary>
    /// <param name="args">The command-line arguments.</param>
    /// <param name="isOutputRedirected">Whether the standard output is redirected.</param>
    /// <returns><see langword="true"/> when the banner and the update check are written; otherwise <see langword="false"/>.</returns>
    public static bool ShouldWriteStartupHeader(
        string[] args,
        bool isOutputRedirected)
    {
        ArgumentNullException.ThrowIfNull(args);

        return !isOutputRedirected &&
               !args.Any(arg =>
                   IsOption(arg, ArgumentCommandConstants.LongOutputJson) ||
                   IsOption(arg, ArgumentCommandConstants.LongStdin) ||
                   arg.Equals(CommandConstants.ArgumentShortVersion, StringComparison.Ordinal) ||
                   arg.Equals(CommandConstants.ArgumentLongVersion, StringComparison.Ordinal));
    }

    /// <summary>
    /// The options of the start-up update check: the tool's package, its own opt-out variable and the version
    /// of the running tool.
    /// </summary>
    /// <returns>The options.</returns>
    public static CliUpdateCheckOptions CreateUpdateCheckOptions()
        => new(PackageId)
        {
            CurrentVersion = CliHelper.GetCurrentVersion(),
            OptOutEnvironmentVariable = NoUpdateCheckVariable,
        };

    private static Task WriteStartupHeaderAsync(string[] args)
    {
        System.Console.OutputEncoding = Encoding.UTF8;

        StartupBanner.Print(GetDisplayVersion());

        // Best effort: nuget.org is asked within 2 seconds, and nothing is written when it does not answer,
        // for a development build, in CI (CI=true) or when ATC_AUTO_FORMATTER_NO_UPDATE_CHECK is set.
        return CliUpdateCheckHelper.CheckForUpdatesAsync(args, CreateUpdateCheckOptions());
    }

    /// <summary>
    /// The version of the running tool, as the banner and <c>--version</c> show it: the informational version
    /// without its build metadata, e.g. <c>0.2.0</c>.
    /// </summary>
    /// <returns>The version, or <c>dev</c> when the assembly has none.</returns>
    public static string GetDisplayVersion()
        => typeof(Program).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion.Split('+')[0] ?? "dev";

    private static bool IsOption(
        string arg,
        string optionName)
        => arg.Equals(optionName, StringComparison.Ordinal) ||
           arg.StartsWith(optionName + "=", StringComparison.Ordinal) ||
           arg.StartsWith(optionName + ":", StringComparison.Ordinal);

    private static string[] SetHelpArgumentIfNeeded(string[] args)
        => args.Length == 0
            ? [CommandConstants.ArgumentShortHelp]
            : args;
}