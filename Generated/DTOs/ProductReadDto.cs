namespace DummyData.Generated.DTOs;

public sealed record ProductReadDto
{
    public required string Category { get; init; }
    public int Id { get; init; }
    public bool InStock { get; init; }
    public required string Name { get; init; }
    public decimal Price { get; init; }
}
