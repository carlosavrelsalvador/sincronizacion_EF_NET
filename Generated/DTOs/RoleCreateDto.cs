namespace DummyData.Generated.DTOs;

public sealed record RoleCreateDto
{
    public bool IsActive { get; init; }
    public required string RoleName { get; init; }
}
