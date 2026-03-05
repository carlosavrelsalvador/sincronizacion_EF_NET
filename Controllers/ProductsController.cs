using DummyData.Data;
using Microsoft.AspNetCore.Mvc;
using DummyData.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DummyData.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public ProductsController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet(Name = "GetDummyProducts")]
    public async Task<ActionResult<IEnumerable<ProductDto>>> Get()
    {
        var products = await _dbContext.Products
            .AsNoTracking()
            .Select(product => new ProductDto(
                product.Id,
                product.Name,
                product.Category,
                product.Price,
                product.InStock
            ))
            .ToListAsync();

        return Ok(products);
    }
}
