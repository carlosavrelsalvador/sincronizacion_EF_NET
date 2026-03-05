namespace DummyData.DTOs;

public record UserDto(
    int UserId,
    string Username,
    string Email,
    int RoleId,
    string RoleName,
    bool IsActive,
    bool IsLocked,
    int FailedAttempts,
    DateTime CreatedAt,
    DateTime? LastLogin
);
