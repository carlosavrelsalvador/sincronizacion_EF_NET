using DummyData.Generated.DTOs;
using DummyData.Models;
using Riok.Mapperly.Abstractions;

namespace DummyData.Generated.Mappers;

[Mapper]
public partial class UserMapper
{
    public partial UserReadDto ToReadDto(User source);
    public partial User ToEntity(UserCreateDto source);
    public partial void ApplyUpdate(UserUpdateDto source, User target);
}
