namespace DummyData.DTOs;

public record RoleDto(
    int RoleId,
    string RoleName,
    bool IsActive,
    DateTime CreatedAt
);
