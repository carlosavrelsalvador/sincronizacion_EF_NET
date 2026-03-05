using DummyData.Data;
using DummyData.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DummyData.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RolesController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet(Name = "GetRoles")]
    public async Task<ActionResult<IEnumerable<RoleDto>>> Get()
    {
        var roles = await dbContext.Roles
            .AsNoTracking()
            .OrderBy(role => role.RoleId)
            .Select(role => new RoleDto(
                role.RoleId,
                role.RoleName,
                role.IsActive,
                role.CreatedAt
            ))
            .ToListAsync();

        return Ok(roles);
    }
}
