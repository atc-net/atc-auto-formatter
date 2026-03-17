namespace Atc.AutoFormatter.CLI.Extensions;

public static class CommandAppExtensions
{
    public static void ConfigureCommands(this CommandApp<RootCommand> app)
    {
        ArgumentNullException.ThrowIfNull(app);

        app.Configure(config =>
        {
            config.AddCommand<FormatCommand>("format")
                .WithDescription("Format files in a directory or a single file")
                .WithExample("format", ".")
                .WithExample("format", "src/MyProject");
        });
    }
}