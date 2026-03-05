namespace DummyData.Generated.DTOs;

public sealed record RoleReadDto
{
    public DateTime CreatedAt { get; init; }
    public bool IsActive { get; init; }
    public int RoleId { get; init; }
    public required string RoleName { get; init; }
}
