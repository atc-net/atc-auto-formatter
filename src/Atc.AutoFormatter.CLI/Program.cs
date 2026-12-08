namespace Atc.AutoFormatter.CLI;

public static class Program
{
    private const int RedirectedOutputWidth = 500;

    public static async Task<int> Main(string[] args)
    {
        ArgumentNullException.ThrowIfNull(args);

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

        var serviceCollection = ServiceCollectionFactory.Create(consoleLoggerConfiguration);

        var app = CommandAppFactory.CreateWithRootCommand<RootCommand>(serviceCollection);
        app.ConfigureCommands();

        // Spectre returns a negative number for invalid arguments; the documented code for every
        // error is 2, so a script or an agent can tell "needs formatting" (1) from "failed" (2).
        var exitCode = await app.RunAsync(args);
        return exitCode < 0
            ? ExitCodes.Error
            : exitCode;
    }

    private static string[] SetHelpArgumentIfNeeded(string[] args)
        => args.Length == 0
            ? [CommandConstants.ArgumentShortHelp]
            : args;
}