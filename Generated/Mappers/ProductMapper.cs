using DummyData.Generated.DTOs;
using DummyData.Models;
using Riok.Mapperly.Abstractions;

namespace DummyData.Generated.Mappers;

[Mapper]
public partial class ProductMapper
{
    public partial ProductReadDto ToReadDto(Product source);
    public partial Product ToEntity(ProductCreateDto source);
    public partial void ApplyUpdate(ProductUpdateDto source, Product target);
}
