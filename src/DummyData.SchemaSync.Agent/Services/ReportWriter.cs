using System.Text;
using System.Text.Json;
using DummyData.SchemaSync.Agent.Domain;

namespace DummyData.SchemaSync.Agent.Services;

public sealed class ReportWriter
{
    public async Task WriteAsync(string outputDirectory, SyncResult result, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(outputDirectory);

        var jsonPath = Path.Combine(outputDirectory, "schema-sync-report.json");
        var markdownPath = Path.Combine(outputDirectory, "schema-sync-report.md");

        await File.WriteAllTextAsync(
            jsonPath,
            JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }),
            cancellationToken);

        var markdown = BuildMarkdown(result);
        await File.WriteAllTextAsync(markdownPath, markdown, cancellationToken);
    }

    private static string BuildMarkdown(SyncResult result)
    {
        var builder = new StringBuilder();

        builder.AppendLine("# Schema Sync Report");
        builder.AppendLine();
        builder.AppendLine($"- Breaking changes: {(result.IsBreaking ? "Yes" : "No")}");
        builder.AppendLine($"- Exit code: {result.ExitCode}");
        builder.AppendLine();

        AppendList(builder, "Errors", result.Errors);
        AppendList(builder, "Warnings", result.Warnings);
        AppendList(builder, "Updated Files", result.UpdatedFiles);
        AppendList(builder, "Schema Added Entities", result.SchemaDiff.AddedEntities);
        AppendList(builder, "Schema Removed Entities", result.SchemaDiff.RemovedEntities);
        AppendList(builder, "Contract Added Fields", result.ContractDiff.DtoAddedFields);
        AppendList(builder, "Contract Removed Fields", result.ContractDiff.DtoRemovedFields);
        AppendList(builder, "Contract Type Changes", result.ContractDiff.TypeChanges);
        AppendList(builder, "Contract Nullability Changes", result.ContractDiff.NullabilityChanges);

        if (result.SchemaDiff.ChangedProperties.Count > 0)
        {
            builder.AppendLine("## Schema Changed Properties");
            foreach (var change in result.SchemaDiff.ChangedProperties)
            {
                builder.AppendLine($"- {change.Entity}.{change.Property}: {change.PreviousSignature} -> {change.CurrentSignature} ({change.ChangeType})");
            }

            builder.AppendLine();
        }

        return builder.ToString();
    }

    private static void AppendList(StringBuilder builder, string title, IReadOnlyCollection<string> values)
    {
        builder.AppendLine($"## {title}");

        if (values.Count == 0)
        {
            builder.AppendLine("- None");
            builder.AppendLine();
            return;
        }

        foreach (var value in values)
        {
            builder.AppendLine($"- {value}");
        }

        builder.AppendLine();
    }
}
