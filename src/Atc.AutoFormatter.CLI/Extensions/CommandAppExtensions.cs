namespace Atc.AutoFormatter.CLI.Extensions;

public static class CommandAppExtensions
{
    public static void ConfigureCommands(this CommandApp<RootCommand> app)
    {
        ArgumentNullException.ThrowIfNull(app);

        app.Configure(config =>
        {
            config.SetApplicationName(Program.PackageId);
            config.SetApplicationVersion(Program.GetDisplayVersion());
            config.UseStrictParsing();

            config.AddCommand<FormatCommand>("format")
                .WithDescription("Format files: XAML with XAML Styler, and final newlines as .editorconfig says.")
                .WithExample("format")
                .WithExample("format", "src/MyApp", "--only", "xaml")
                .WithExample("format", "--stdin", "Views/MainView.xaml");

            config.AddCommand<CheckCommand>("check")
                .WithDescription("Report files that need formatting without changing them. Exit code 1 when a file needs formatting or on an error.")
                .WithExample("check", "--only", "xaml")
                .WithExample("check", "src", "--json");

            config.AddBranch("xaml-settings", branch =>
            {
                branch.SetDescription("Create or show XAML Styler settings (Settings.XamlStyler).");

                branch.AddCommand<XamlSettingsCreateCommand>("create")
                    .WithDescription("Write a Settings.XamlStyler with every setting, indentation taken from .editorconfig.")
                    .WithExample("xaml-settings", "create");

                branch.AddCommand<XamlSettingsShowCommand>("show")
                    .WithDescription("Show the settings a XAML file is formatted with, and where each value comes from.")
                    .WithExample("xaml-settings", "show", "Views/MainView.xaml");
            });
        });
    }
}