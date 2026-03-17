namespace Atc.AutoFormatter.CLI.Commands;

public sealed class RootCommand : AsyncCommand<RootCommandSettings>
{
    private readonly ILogger<RootCommand> logger;

    public RootCommand(ILogger<RootCommand> logger)
    {
        this.logger = logger;
    }

    public override Task<int> ExecuteAsync(
        CommandContext context,
        RootCommandSettings settings,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(settings);

        logger.LogInformation("Use -h to see available commands.");
        return Task.FromResult(0);
    }
}