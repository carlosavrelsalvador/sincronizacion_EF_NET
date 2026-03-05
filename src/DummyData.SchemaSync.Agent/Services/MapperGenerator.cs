using System.Text;
using DummyData.SchemaSync.Agent.Domain;

namespace DummyData.SchemaSync.Agent.Services;

public sealed class MapperGenerator
{
    public List<GeneratedFile> GenerateMappers(IEnumerable<EntityDescriptor> entities, IReadOnlyList<string> includeEntities)
    {
        var selected = includeEntities.Count == 0
            ? entities
            : entities.Where(entity => includeEntities.Contains(entity.Name, StringComparer.OrdinalIgnoreCase));

        return selected
            .OrderBy(entity => entity.Name, StringComparer.Ordinal)
            .Select(BuildMapper)
            .ToList();
    }

    private static GeneratedFile BuildMapper(EntityDescriptor entity)
    {
        var mapperName = $"{entity.Name}Mapper";
        var builder = new StringBuilder();

        builder.AppendLine("using DummyData.Generated.DTOs;");
        builder.AppendLine("using DummyData.Models;");
        builder.AppendLine("using Riok.Mapperly.Abstractions;");
        builder.AppendLine();
        builder.AppendLine("namespace DummyData.Generated.Mappers;");
        builder.AppendLine();
        builder.AppendLine("[Mapper]");
        builder.AppendLine($"public partial class {mapperName}");
        builder.AppendLine("{");
        builder.AppendLine($"    public partial {entity.Name}ReadDto ToReadDto({entity.Name} source);");
        builder.AppendLine($"    public partial {entity.Name} ToEntity({entity.Name}CreateDto source);");
        builder.AppendLine($"    public partial void ApplyUpdate({entity.Name}UpdateDto source, {entity.Name} target);");
        builder.AppendLine("}");

        return new GeneratedFile(Path.Combine("Generated", "Mappers", $"{mapperName}.cs"), builder.ToString());
    }
}
