using DummyData.Generated.DTOs;
using DummyData.Models;
using Riok.Mapperly.Abstractions;

namespace DummyData.Generated.Mappers;

[Mapper]
public partial class RoleMapper
{
    public partial RoleReadDto ToReadDto(Role source);
    public partial Role ToEntity(RoleCreateDto source);
    public partial void ApplyUpdate(RoleUpdateDto source, Role target);
}
