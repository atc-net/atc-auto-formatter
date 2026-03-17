namespace Atc.AutoFormatter.CLI.Commands;

public sealed class FormatCommand : AsyncCommand<FormatCommandSettings>
{
    private readonly FormatterEngine engine;
    private readonly ILogger<FormatCommand> logger;

    public FormatCommand(
        FormatterEngine engine,
        ILogger<FormatCommand> logger)
    {
        this.engine = engine;
        this.logger = logger;
    }

    public override Task<int> ExecuteAsync(
        CommandContext context,
        FormatCommandSettings settings,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(settings);

        var path = settings.Path ?? Directory.GetCurrentDirectory();

#pragma warning disable CA1848, CA1873
        logger.LogInformation("Formatting: {Path}", path);

        var fixedCount = engine.Format(path);

        logger.LogInformation("Done. {Count} file(s) modified.", fixedCount);
#pragma warning restore CA1848, CA1873

        return Task.FromResult(ConsoleExitStatusCodes.Success);
    }
}