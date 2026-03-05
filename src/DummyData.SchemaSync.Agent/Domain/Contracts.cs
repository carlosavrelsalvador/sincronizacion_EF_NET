namespace DummyData.SchemaSync.Agent.Domain;

public sealed record SyncResult(
    bool IsBreaking,
    List<string> UpdatedFiles,
    List<string> Warnings,
    List<string> Errors,
    SchemaDiff SchemaDiff,
    ContractDiff ContractDiff,
    int ExitCode)
{
    public static SyncResult Fail(string error) => new(
        false,
        new List<string>(),
        new List<string>(),
        new List<string> { error },
        new SchemaDiff(),
        new ContractDiff(),
        1);
}

public sealed record SchemaDiff(
    List<string> AddedEntities,
    List<string> RemovedEntities,
    List<PropertyChange> ChangedProperties)
{
    public SchemaDiff() : this(new List<string>(), new List<string>(), new List<PropertyChange>())
    {
    }
}

public sealed record PropertyChange(
    string Entity,
    string Property,
    string PreviousSignature,
    string CurrentSignature,
    string ChangeType);

public sealed record ContractDiff(
    List<string> DtoAddedFields,
    List<string> DtoRemovedFields,
    List<string> TypeChanges,
    List<string> NullabilityChanges)
{
    public ContractDiff() : this(new List<string>(), new List<string>(), new List<string>(), new List<string>())
    {
    }

    public bool HasBreakingChanges => DtoRemovedFields.Count > 0 || TypeChanges.Count > 0 || NullabilityChanges.Count > 0;
}

public sealed record EntityDescriptor(string Name, List<PropertyDescriptor> Properties);

public sealed record PropertyDescriptor(string Name, string TypeName, bool IsNullable, bool IsScalar)
{
    public string Signature => IsNullable && !TypeName.EndsWith("?") ? $"{TypeName}?" : TypeName;
}

public sealed record GeneratedFile(string RelativePath, string Content);
