namespace Atc.AutoFormatter.CLI.Commands;

/// <summary>
/// Writes a <c>Settings.XamlStyler</c> with every setting, so the Visual Studio extension and this
/// tool format alike. <c>IndentSize</c> and <c>IndentWithTabs</c> come from <c>.editorconfig</c>
/// and are always written, so the file states the indentation explicitly instead of leaving it to
/// each editor's settings. The <c>.xaml</c> section of <c>.editorconfig</c> is used, or the
/// <c>.axaml</c> section when the folder holds only Avalonia files.
/// </summary>
public sealed class XamlSettingsCreateCommand : AsyncCommand<XamlSettingsCreateCommandSettings>
{
    private readonly ILogger<XamlSettingsCreateCommand> logger;

    public XamlSettingsCreateCommand(ILogger<XamlSettingsCreateCommand> logger)
    {
        this.logger = logger;
    }

    public override async Task<int> ExecuteAsync(
        CommandContext context,
        XamlSettingsCreateCommandSettings settings,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(settings);

        var currentDirectory = Directory.GetCurrentDirectory();
        var folder = settings.Folder is null
            ? XamlStylerSettingsResolver.FindSearchBoundary(currentDirectory) ?? currentDirectory
            : Path.GetFullPath(settings.Folder);

        if (!Directory.Exists(folder))
        {
            Log.FolderNotFound(logger, folder);
            return ConsoleExitStatusCodes.Failure;
        }

        var path = Path.Combine(folder, XamlStylerSettingsResolver.ConfigFileName);
        if (File.Exists(path) && !settings.Force)
        {
            Log.SettingsFileExists(logger, path);
            return ConsoleExitStatusCodes.Failure;
        }

        var options = CreateOptions(folder, useEditorConfig: !settings.NoEditorConfig, logger);
        await File.WriteAllTextAsync(
            path,
            XamlStylerConfigFile.CreateJson(options),
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
            cancellationToken);

        Log.SettingsFileCreated(logger, path, options.IndentSize, options.IndentWithTabs == true);
        return ConsoleExitStatusCodes.Success;
    }

    private static XamlStylerOptions CreateOptions(
        string folder,
        bool useEditorConfig,
        ILogger logger)
    {
        var options = new XamlStylerOptions();

        if (useEditorConfig)
        {
            var editorConfig = ResolveEditorConfig(folder, logger);

            if (editorConfig.IndentSize is { } indentSize)
            {
                options.IndentSize = indentSize;
            }

            if (editorConfig.IndentStyle is { } indentStyle)
            {
                options.IndentWithTabs = string.Equals(indentStyle, "tab", StringComparison.OrdinalIgnoreCase);
            }
        }

        options.IndentWithTabs ??= false;
        return options;
    }

    private static EditorConfigProperties ResolveEditorConfig(
        string folder,
        ILogger logger)
    {
        var resolver = new EditorConfigResolver();
        var xaml = resolver.Resolve(Path.Combine(folder, "MainWindow.xaml"));
        var axaml = resolver.Resolve(Path.Combine(folder, "MainWindow.axaml"));

        var hasXaml = ContainsFiles(folder, "*.xaml");
        var hasAxaml = ContainsFiles(folder, "*.axaml");

        if (hasAxaml && !hasXaml)
        {
            return axaml;
        }

        var differs = xaml.IndentSize != axaml.IndentSize
                      || !string.Equals(xaml.IndentStyle, axaml.IndentStyle, StringComparison.OrdinalIgnoreCase);
        if (hasXaml && hasAxaml && differs)
        {
            Log.IndentationDiffers(logger);
        }

        return xaml;
    }

    private static bool ContainsFiles(
        string folder,
        string searchPattern)
        => Directory
            .EnumerateFiles(
                folder,
                searchPattern,
                new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true })
            .Any();
}