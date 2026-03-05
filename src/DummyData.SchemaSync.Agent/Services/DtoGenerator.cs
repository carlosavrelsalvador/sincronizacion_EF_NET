using System.Text;
using DummyData.SchemaSync.Agent.Config;
using DummyData.SchemaSync.Agent.Domain;

namespace DummyData.SchemaSync.Agent.Services;

public sealed class DtoGenerator(SchemaSyncConfig config)
{
    public List<GeneratedFile> GenerateDtos(IEnumerable<EntityDescriptor> entities, IReadOnlyList<string> includeEntities)
    {
        var selected = includeEntities.Count == 0
            ? entities
            : entities.Where(entity => includeEntities.Contains(entity.Name, StringComparer.OrdinalIgnoreCase));

        return selected
            .Where(entity => !config.ExcludedTables.Contains(entity.Name))
            .SelectMany(entity => new[]
            {
                BuildReadDto(entity),
                BuildCreateDto(entity),
                BuildUpdateDto(entity)
            })
            .OrderBy(file => file.RelativePath, StringComparer.Ordinal)
            .ToList();
    }

    private GeneratedFile BuildReadDto(EntityDescriptor entity)
    {
        var fields = entity.Properties
            .Where(property => property.IsScalar)
            .Where(property => !config.SensitiveFields.Contains(property.Name))
            .OrderBy(property => property.Name, StringComparer.Ordinal)
            .ToList();

        return new GeneratedFile(
            Path.Combine("Generated", "DTOs", $"{entity.Name}ReadDto.cs"),
            BuildDtoContent(entity.Name, "Read", fields, forUpdate: false));
    }

    private GeneratedFile BuildCreateDto(EntityDescriptor entity)
    {
        var fields = entity.Properties
            .Where(property => property.IsScalar)
            .Where(property => !IsKeyField(entity.Name, property.Name))
            .Where(property => !string.Equals(property.Name, "CreatedAt", StringComparison.OrdinalIgnoreCase))
            .Where(property => !config.SensitiveFields.Contains(property.Name))
            .OrderBy(property => property.Name, StringComparer.Ordinal)
            .ToList();

        return new GeneratedFile(
            Path.Combine("Generated", "DTOs", $"{entity.Name}CreateDto.cs"),
            BuildDtoContent(entity.Name, "Create", fields, forUpdate: false));
    }

    private GeneratedFile BuildUpdateDto(EntityDescriptor entity)
    {
        var fields = entity.Properties
            .Where(property => property.IsScalar)
            .Where(property => !IsKeyField(entity.Name, property.Name))
            .Where(property => !string.Equals(property.Name, "CreatedAt", StringComparison.OrdinalIgnoreCase))
            .Where(property => !config.SensitiveFields.Contains(property.Name))
            .OrderBy(property => property.Name, StringComparer.Ordinal)
            .Select(ToUpdateField)
            .ToList();

        return new GeneratedFile(
            Path.Combine("Generated", "DTOs", $"{entity.Name}UpdateDto.cs"),
            BuildDtoContent(entity.Name, "Update", fields, forUpdate: true));
    }

    private static PropertyDescriptor ToUpdateField(PropertyDescriptor property)
    {
        if (property.IsNullable)
        {
            return property;
        }

        if (property.TypeName == "string" || property.TypeName == "byte[]")
        {
            return property with { IsNullable = true };
        }

        return property with { TypeName = property.TypeName + "?", IsNullable = false };
    }

    private static bool IsKeyField(string entityName, string propertyName)
    {
        return string.Equals(propertyName, "Id", StringComparison.OrdinalIgnoreCase)
            || string.Equals(propertyName, entityName + "Id", StringComparison.OrdinalIgnoreCase);
    }

    private static string BuildDtoContent(string entityName, string suffix, IReadOnlyList<PropertyDescriptor> fields, bool forUpdate)
    {
        var dtoName = $"{entityName}{suffix}Dto";

        var builder = new StringBuilder();
        builder.AppendLine("namespace DummyData.Generated.DTOs;");
        builder.AppendLine();
        builder.AppendLine($"public sealed record {dtoName}");
        builder.AppendLine("{");

        foreach (var field in fields)
        {
            var typeSignature = field.Signature;
            if (!field.IsNullable && !forUpdate && field.TypeName == "string")
            {
                builder.AppendLine($"    public required {typeSignature} {field.Name} {{ get; init; }}");
                continue;
            }

            builder.AppendLine($"    public {typeSignature} {field.Name} {{ get; init; }}");
        }

        builder.AppendLine("}");
        return builder.ToString();
    }
}
