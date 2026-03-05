using System.Text.Json;

namespace DummyData.SchemaSync.Agent.Config;

public sealed class SchemaSyncConfig
{
    public HashSet<string> ExcludedTables { get; init; } = new(StringComparer.OrdinalIgnoreCase);
    public HashSet<string> SensitiveFields { get; init; } = new(StringComparer.OrdinalIgnoreCase)
    {
        "PasswordHash",
        "PasswordSalt"
    };

    public static SchemaSyncConfig Load(string path)
    {
        if (!File.Exists(path))
        {
            return new SchemaSyncConfig();
        }

        var content = File.ReadAllText(path);
        var parsed = JsonSerializer.Deserialize<SchemaSyncConfig>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return parsed ?? new SchemaSyncConfig();
    }
}
