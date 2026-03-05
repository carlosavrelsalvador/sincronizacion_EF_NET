using DummyData.SchemaSync.Agent.Domain;

namespace DummyData.SchemaSync.Agent.Services;

public sealed class ContractDiffService(CSharpModelParser parser)
{
    public ContractDiff BuildDiff(string existingDtosDirectory, IEnumerable<GeneratedFile> newDtos)
    {
        var previous = parser.ParseDtoSignatures(existingDtosDirectory);
        var current = ParseGeneratedDtos(newDtos);

        var addedFields = new List<string>();
        var removedFields = new List<string>();
        var typeChanges = new List<string>();
        var nullabilityChanges = new List<string>();

        foreach (var (dto, currentFields) in current.OrderBy(item => item.Key, StringComparer.Ordinal))
        {
            previous.TryGetValue(dto, out var previousFields);
            previousFields ??= new Dictionary<string, string>(StringComparer.Ordinal);

            foreach (var (field, type) in currentFields.OrderBy(item => item.Key, StringComparer.Ordinal))
            {
                if (!previousFields.TryGetValue(field, out var previousType))
                {
                    addedFields.Add($"{dto}.{field} ({type})");
                    continue;
                }

                if (!string.Equals(Normalize(previousType), Normalize(type), StringComparison.Ordinal))
                {
                    if (Normalize(previousType).TrimEnd('?') == Normalize(type).TrimEnd('?'))
                    {
                        nullabilityChanges.Add($"{dto}.{field}: {previousType} -> {type}");
                    }
                    else
                    {
                        typeChanges.Add($"{dto}.{field}: {previousType} -> {type}");
                    }
                }
            }

            foreach (var field in previousFields.Keys.OrderBy(name => name, StringComparer.Ordinal))
            {
                if (!currentFields.ContainsKey(field))
                {
                    removedFields.Add($"{dto}.{field}");
                }
            }
        }

        return new ContractDiff(addedFields, removedFields, typeChanges, nullabilityChanges);
    }

    private static string Normalize(string input) => input.Replace(" ", string.Empty, StringComparison.Ordinal);

    private static Dictionary<string, Dictionary<string, string>> ParseGeneratedDtos(IEnumerable<GeneratedFile> generatedDtos)
    {
        var output = new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);

        foreach (var dto in generatedDtos)
        {
            var dtoName = Path.GetFileNameWithoutExtension(dto.RelativePath);
            var fields = new Dictionary<string, string>(StringComparer.Ordinal);

            foreach (var line in dto.Content.Split('\n', StringSplitOptions.RemoveEmptyEntries))
            {
                var trimmed = line.Trim();
                if (!trimmed.StartsWith("public ", StringComparison.Ordinal) ||
                    !trimmed.Contains("{ get; init; }", StringComparison.Ordinal))
                {
                    continue;
                }

                var chunks = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (chunks.Length < 3)
                {
                    continue;
                }

                var typeIndex = chunks[1] == "required" ? 2 : 1;
                var fieldNameIndex = typeIndex + 1;
                if (fieldNameIndex >= chunks.Length)
                {
                    continue;
                }

                var type = chunks[typeIndex];
                var field = chunks[fieldNameIndex];
                fields[field] = type;
            }

            output[dtoName] = fields;
        }

        return output;
    }
}
