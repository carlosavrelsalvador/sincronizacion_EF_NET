using DummyData.SchemaSync.Agent.Config;
using DummyData.SchemaSync.Agent.Domain;
using DummyData.SchemaSync.Agent.Services;

var root = RepositoryLocator.FindRoot(Directory.GetCurrentDirectory());
CliOptions options;
try
{
    options = CliParser.Parse(args);
}
catch (ArgumentException ex)
{
    Console.Error.WriteLine(ex.Message);
    CliParser.PrintHelp();
    return 1;
}

if (options.ShowHelp)
{
    CliParser.PrintHelp();
    return 0;
}

var config = SchemaSyncConfig.Load(Path.Combine(root, "schema-sync.json"));

var parser = new CSharpModelParser();
var dtoGenerator = new DtoGenerator(config);
var mapperGenerator = new MapperGenerator();
var contractDiffService = new ContractDiffService(parser);
var reporter = new ReportWriter();
var scaffolder = new EfScaffolder();
var synchronizationService = new SynchronizationService(
    root,
    config,
    parser,
    dtoGenerator,
    mapperGenerator,
    contractDiffService,
    reporter,
    scaffolder);

var result = options.Command switch
{
    SyncCommand.Check => await synchronizationService.RunCheckAsync(options),
    SyncCommand.Run => await synchronizationService.RunSyncAsync(options),
    SyncCommand.Dto => await synchronizationService.RunDtoAsync(options),
    _ => SyncResult.Fail("Unknown command.")
};

return result.ExitCode;
