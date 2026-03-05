namespace DummyData.Generated.DTOs;

public sealed record ProductUpdateDto
{
    public string? Category { get; init; }
    public bool? InStock { get; init; }
    public string? Name { get; init; }
    public decimal? Price { get; init; }
}
