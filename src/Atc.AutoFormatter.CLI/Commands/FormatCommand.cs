namespace Atc.AutoFormatter.CLI.Commands;

public sealed class FormatCommand : AsyncCommand<FormatCommandSettings>
{
    private readonly ILogger<FormatCommand> logger;

    public FormatCommand(ILogger<FormatCommand> logger)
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

        return Task.FromResult(FormatRunner.Run(settings, write: true, logger));
    }
}