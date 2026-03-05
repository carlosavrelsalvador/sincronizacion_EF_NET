namespace DummyData.Generated.DTOs;

public sealed record ProductCreateDto
{
    public required string Category { get; init; }
    public bool InStock { get; init; }
    public required string Name { get; init; }
    public decimal Price { get; init; }
}
