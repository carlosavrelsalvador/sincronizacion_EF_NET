namespace DummyData.Generated.DTOs;

public sealed record UserUpdateDto
{
    public string? Email { get; init; }
    public int? FailedAttempts { get; init; }
    public bool? IsActive { get; init; }
    public bool? IsLocked { get; init; }
    public DateTime? LastLogin { get; init; }
    public int? RoleId { get; init; }
    public string? Username { get; init; }
}
