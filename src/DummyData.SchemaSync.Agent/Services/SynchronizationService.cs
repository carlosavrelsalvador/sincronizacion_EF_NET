using DummyData.SchemaSync.Agent.Config;
using DummyData.SchemaSync.Agent.Domain;

namespace DummyData.SchemaSync.Agent.Services;

public sealed class SynchronizationService(
    string root,
    SchemaSyncConfig config,
    CSharpModelParser parser,
    DtoGenerator dtoGenerator,
    MapperGenerator mapperGenerator,
    ContractDiffService contractDiffService,
    ReportWriter reportWriter,
    EfScaffolder scaffolder)
{
    private readonly string _root = root;
    private readonly SchemaSyncConfig _config = config;
    private readonly CSharpModelParser _parser = parser;
    private readonly DtoGenerator _dtoGenerator = dtoGenerator;
    private readonly MapperGenerator _mapperGenerator = mapperGenerator;
    private readonly ContractDiffService _contractDiffService = contractDiffService;
    private readonly ReportWriter _reportWriter = reportWriter;
    private readonly EfScaffolder _scaffolder = scaffolder;

    public async Task<SyncResult> RunCheckAsync(CliOptions options)
    {
        return await ExecuteWithScaffoldAsync(options, apply: false, CancellationToken.None);
    }

    public async Task<SyncResult> RunSyncAsync(CliOptions options)
    {
        return await ExecuteWithScaffoldAsync(options, apply: true, CancellationToken.None);
    }

    public async Task<SyncResult> RunDtoAsync(CliOptions options)
    {
        var entities = _parser.ParseEntitiesFromDirectory(Path.Combine(_root, "Models"));

        if (entities.Count == 0)
        {
            var empty = SyncResult.Fail("No entities found in Models directory.");
            await _reportWriter.WriteAsync(options.ReportOut, empty, CancellationToken.None);
            return empty;
        }

        var dtos = _dtoGenerator.GenerateDtos(entities, options.Entities);
        var mappers = _mapperGenerator.GenerateMappers(entities, options.Entities);
        var contractDiff = _contractDiffService.BuildDiff(Path.Combine(_root, "Generated", "DTOs"), dtos);

        var updatedFiles = WriteGeneratedFiles(dtos.Concat(mappers));
        var result = new SyncResult(
            contractDiff.HasBreakingChanges,
            updatedFiles,
            new List<string>(),
            new List<string>(),
            new SchemaDiff(),
            contractDiff,
            contractDiff.HasBreakingChanges ? 2 : 0);

        await _reportWriter.WriteAsync(options.ReportOut, result, CancellationToken.None);
        return result;
    }

    private async Task<SyncResult> ExecuteWithScaffoldAsync(CliOptions options, bool apply, CancellationToken cancellationToken)
    {
        var temp = Path.Combine(Path.GetTempPath(), "schema-sync", Guid.NewGuid().ToString("N"));
        var scaffoldTarget = Path.Combine(temp, "scaffold");

        Directory.CreateDirectory(scaffoldTarget);

        var scaffoldResult = await _scaffolder.ScaffoldAsync(_root, options.ConnectionString!, scaffoldTarget, cancellationToken);
        if (!scaffoldResult.Success)
        {
            var failed = SyncResult.Fail("dotnet ef scaffold failed.");
            failed.Errors.Add(scaffoldResult.StdErr);
            await _reportWriter.WriteAsync(options.ReportOut, failed, cancellationToken);
            return failed;
        }

        var scaffoldEntities = _parser.ParseEntitiesFromDirectory(Path.Combine(scaffoldTarget, "Entities"));
        var currentEntities = _parser.ParseEntitiesFromDirectory(Path.Combine(_root, "Models"));

        var schemaDiff = BuildSchemaDiff(currentEntities, scaffoldEntities);
        var generatedDtos = _dtoGenerator.GenerateDtos(scaffoldEntities, options.Entities);
        var generatedMappers = _mapperGenerator.GenerateMappers(scaffoldEntities, options.Entities);
        var contractDiff = _contractDiffService.BuildDiff(Path.Combine(_root, "Generated", "DTOs"), generatedDtos);

        var warnings = new List<string>();
        if (schemaDiff.AddedEntities.Count == 0 && schemaDiff.RemovedEntities.Count == 0 && schemaDiff.ChangedProperties.Count == 0)
        {
            warnings.Add("No schema changes detected between scaffold output and current models.");
        }

        var updatedFiles = new List<string>();

        if (apply)
        {
            updatedFiles.AddRange(CopyScaffoldedModel(scaffoldTarget));
            updatedFiles.AddRange(WriteGeneratedFiles(generatedDtos.Concat(generatedMappers)));
        }

        var isBreaking = contractDiff.HasBreakingChanges;
        var result = new SyncResult(
            isBreaking,
            updatedFiles,
            warnings,
            new List<string>(),
            schemaDiff,
            contractDiff,
            isBreaking ? 2 : 0);

        await _reportWriter.WriteAsync(options.ReportOut, result, cancellationToken);
        return result;
    }

    private List<string> CopyScaffoldedModel(string scaffoldTarget)
    {
        var updated = new List<string>();

        var entitySource = Path.Combine(scaffoldTarget, "Entities");
        var contextSource = Path.Combine(scaffoldTarget, "DbContext");

        var entityDestination = Path.Combine(_root, "Generated", "Entities");
        var contextDestination = Path.Combine(_root, "Generated", "DbContext");

        Directory.CreateDirectory(entityDestination);
        Directory.CreateDirectory(contextDestination);

        foreach (var source in Directory.GetFiles(entitySource, "*.cs", SearchOption.TopDirectoryOnly))
        {
            var destination = Path.Combine(entityDestination, Path.GetFileName(source));
            File.Copy(source, destination, true);
            updated.Add(Path.GetRelativePath(_root, destination));
        }

        foreach (var source in Directory.GetFiles(contextSource, "*.cs", SearchOption.TopDirectoryOnly))
        {
            var destination = Path.Combine(contextDestination, Path.GetFileName(source));
            File.Copy(source, destination, true);
            updated.Add(Path.GetRelativePath(_root, destination));
        }

        return updated;
    }

    private List<string> WriteGeneratedFiles(IEnumerable<GeneratedFile> files)
    {
        var updated = new List<string>();

        foreach (var file in files.OrderBy(item => item.RelativePath, StringComparer.Ordinal))
        {
            var fullPath = Path.Combine(_root, file.RelativePath);
            var directory = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(fullPath, file.Content);
            updated.Add(file.RelativePath);
        }

        return updated;
    }

    private SchemaDiff BuildSchemaDiff(IReadOnlyList<EntityDescriptor> currentEntities, IReadOnlyList<EntityDescriptor> scaffoldEntities)
    {
        var currentByName = currentEntities.ToDictionary(entity => entity.Name, StringComparer.OrdinalIgnoreCase);
        var scaffoldByName = scaffoldEntities.ToDictionary(entity => entity.Name, StringComparer.OrdinalIgnoreCase);

        var addedEntities = scaffoldByName.Keys
            .Where(name => !currentByName.ContainsKey(name))
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToList();

        var removedEntities = currentByName.Keys
            .Where(name => !scaffoldByName.ContainsKey(name))
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToList();

        var changedProperties = new List<PropertyChange>();

        foreach (var shared in currentByName.Keys.Intersect(scaffoldByName.Keys, StringComparer.OrdinalIgnoreCase))
        {
            var previous = currentByName[shared].Properties.ToDictionary(property => property.Name, StringComparer.OrdinalIgnoreCase);
            var current = scaffoldByName[shared].Properties.ToDictionary(property => property.Name, StringComparer.OrdinalIgnoreCase);

            foreach (var property in previous.Keys.Union(current.Keys, StringComparer.OrdinalIgnoreCase))
            {
                var hasPrevious = previous.TryGetValue(property, out var before);
                var hasCurrent = current.TryGetValue(property, out var after);

                if (!hasPrevious && hasCurrent)
                {
                    changedProperties.Add(new PropertyChange(shared, property, "<missing>", after!.Signature, "Added"));
                    continue;
                }

                if (hasPrevious && !hasCurrent)
                {
                    changedProperties.Add(new PropertyChange(shared, property, before!.Signature, "<missing>", "Removed"));
                    continue;
                }

                if (before!.Signature != after!.Signature)
                {
                    changedProperties.Add(new PropertyChange(shared, property, before.Signature, after.Signature, "Changed"));
                }
            }
        }

        return new SchemaDiff(addedEntities, removedEntities, changedProperties.OrderBy(change => change.Entity).ThenBy(change => change.Property).ToList());
    }
}
