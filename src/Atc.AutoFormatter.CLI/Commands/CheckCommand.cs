namespace Atc.AutoFormatter.CLI.Commands;

public sealed class CheckCommand : AsyncCommand<FormatCommandSettings>
{
    private readonly ILogger<CheckCommand> logger;

    public CheckCommand(ILogger<CheckCommand> logger)
    {
        this.logger = logger;
    }

    public override Task<int> ExecuteAsync(
        CommandContext context,
        FormatCommandSettings settings,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(settings);

        return Task.FromResult(FormatRunner.Run(settings, write: false, logger));
    }
}