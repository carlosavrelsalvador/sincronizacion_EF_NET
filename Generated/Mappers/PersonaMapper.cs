using DummyData.Generated.DTOs;
using DummyData.Models;
using Riok.Mapperly.Abstractions;

namespace DummyData.Generated.Mappers;

[Mapper]
public partial class PersonaMapper
{
    public partial PersonaReadDto ToReadDto(Persona source);
    public partial Persona ToEntity(PersonaCreateDto source);
    public partial void ApplyUpdate(PersonaUpdateDto source, Persona target);
}
