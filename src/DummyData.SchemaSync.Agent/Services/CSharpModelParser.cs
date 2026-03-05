using System.Text.RegularExpressions;
using DummyData.SchemaSync.Agent.Domain;

namespace DummyData.SchemaSync.Agent.Services;

public sealed class CSharpModelParser
{
    private static readonly Regex ClassRegex = new(@"class\s+(?<name>\w+)", RegexOptions.Compiled);
    private static readonly Regex PropertyRegex = new(@"public\s+(?<type>[\w\?\<\>\[\],\.]+)\s+(?<name>\w+)\s*\{\s*get;\s*set;\s*\}", RegexOptions.Compiled);

    public List<EntityDescriptor> ParseEntitiesFromDirectory(string directoryPath)
    {
        if (!Directory.Exists(directoryPath))
        {
            return new List<EntityDescriptor>();
        }

        return Directory.GetFiles(directoryPath, "*.cs", SearchOption.TopDirectoryOnly)
            .Select(ParseEntityFromFile)
            .Where(entity => entity is not null)
            .Cast<EntityDescriptor>()
            .OrderBy(entity => entity.Name, StringComparer.Ordinal)
            .ToList();
    }

    public Dictionary<string, Dictionary<string, string>> ParseDtoSignatures(string directoryPath)
    {
        var output = new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);

        if (!Directory.Exists(directoryPath))
        {
            return output;
        }

        foreach (var file in Directory.GetFiles(directoryPath, "*.cs", SearchOption.TopDirectoryOnly))
        {
            var content = File.ReadAllText(file);
            var classMatch = ClassRegex.Match(content);
            if (!classMatch.Success)
            {
                continue;
            }

            var dtoName = classMatch.Groups["name"].Value;
            var props = PropertyRegex.Matches(content)
                .Select(match => new
                {
                    Type = match.Groups["type"].Value.Trim(),
                    Name = match.Groups["name"].Value.Trim()
                })
                .OrderBy(property => property.Name, StringComparer.Ordinal)
                .ToDictionary(property => property.Name, property => property.Type, StringComparer.Ordinal);

            output[dtoName] = props;
        }

        return output;
    }

    public EntityDescriptor? ParseEntityFromFile(string filePath)
    {
        var content = File.ReadAllText(filePath);
        var classMatch = ClassRegex.Match(content);

        if (!classMatch.Success)
        {
            return null;
        }

        var name = classMatch.Groups["name"].Value;
        var properties = PropertyRegex.Matches(content)
            .Select(match => BuildPropertyDescriptor(match.Groups["name"].Value.Trim(), match.Groups["type"].Value.Trim()))
            .OrderBy(property => property.Name, StringComparer.Ordinal)
            .ToList();

        return new EntityDescriptor(name, properties);
    }

    private static PropertyDescriptor BuildPropertyDescriptor(string name, string rawType)
    {
        var normalized = rawType.Trim();
        var nullable = normalized.EndsWith("?", StringComparison.Ordinal);
        var typeName = nullable ? normalized[..^1] : normalized;

        return new PropertyDescriptor(name, typeName, nullable, IsScalar(typeName));
    }

    private static bool IsScalar(string typeName)
    {
        var known = new HashSet<string>(StringComparer.Ordinal)
        {
            "string", "int", "long", "short", "byte", "bool", "decimal", "double", "float",
            "DateTime", "DateOnly", "TimeOnly", "Guid", "byte[]"
        };

        if (known.Contains(typeName))
        {
            return true;
        }

        if (typeName.StartsWith("ICollection<", StringComparison.Ordinal) ||
            typeName.StartsWith("IEnumerable<", StringComparison.Ordinal) ||
            typeName.Contains('<'))
        {
            return false;
        }

        return false;
    }
}
