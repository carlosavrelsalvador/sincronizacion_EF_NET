namespace DummyData.SchemaSync.Agent.Domain;

public enum SyncCommand
{
    Check,
    Run,
    Dto
}

public sealed record CliOptions(
    SyncCommand Command,
    string? ConnectionString,
    string ReportOut,
    bool Apply,
    IReadOnlyList<string> Entities,
    bool ShowHelp)
{
    public static CliOptions Default() => new(
        SyncCommand.Check,
        null,
        Path.Combine(Directory.GetCurrentDirectory(), "artifacts"),
        false,
        Array.Empty<string>(),
        false);
}

public static class CliParser
{
    public static CliOptions Parse(string[] args)
    {
        if (args.Length == 0)
        {
            return CliOptions.Default() with { ShowHelp = true };
        }

        var command = args[0].ToLowerInvariant() switch
        {
            "check" => SyncCommand.Check,
            "run" => SyncCommand.Run,
            "dto" => SyncCommand.Dto,
            "--help" or "-h" => SyncCommand.Check,
            _ => throw new ArgumentException($"Unsupported command '{args[0]}'.")
        };

        if (args[0] is "--help" or "-h")
        {
            return CliOptions.Default() with { ShowHelp = true };
        }

        string? connectionString = null;
        var reportOut = Path.Combine(Directory.GetCurrentDirectory(), "artifacts");
        var apply = false;
        var entities = new List<string>();

        for (var index = 1; index < args.Length; index++)
        {
            var token = args[index];
            switch (token)
            {
                case "--connection":
                    connectionString = RequireValue(args, ref index, token);
                    break;
                case "--report-out":
                    reportOut = RequireValue(args, ref index, token);
                    break;
                case "--apply":
                    apply = true;
                    break;
                case "--entity":
                    entities.Add(RequireValue(args, ref index, token));
                    break;
                case "--help":
                case "-h":
                    return CliOptions.Default() with { ShowHelp = true };
                default:
                    throw new ArgumentException($"Unsupported option '{token}'.");
            }
        }

        if ((command is SyncCommand.Check or SyncCommand.Run) && string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("--connection is required for check/run commands.");
        }

        if (command is SyncCommand.Run && !apply)
        {
            throw new ArgumentException("run command requires --apply to mutate generated files.");
        }

        return new CliOptions(command, connectionString, reportOut, apply, entities, false);
    }

    public static void PrintHelp()
    {
        Console.WriteLine("schema-sync usage:");
        Console.WriteLine("  schema-sync check --connection \"<...>\" --report-out \"./artifacts\"");
        Console.WriteLine("  schema-sync run --connection \"<...>\" --apply --report-out \"./artifacts\"");
        Console.WriteLine("  schema-sync dto [--entity User --entity Role] --report-out \"./artifacts\"");
    }

    private static string RequireValue(string[] args, ref int index, string option)
    {
        if (index + 1 >= args.Length)
        {
            throw new ArgumentException($"Option '{option}' requires a value.");
        }

        index++;
        return args[index];
    }
}

public static class RepositoryLocator
{
    public static string FindRoot(string start)
    {
        var directory = new DirectoryInfo(start);

        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "DummyData.sln")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate DummyData.sln from the current working directory.");
    }
}
