using DummyData.Data;
using DummyData.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DummyData.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet(Name = "GetUsers")]
    public async Task<ActionResult<IEnumerable<UserDto>>> Get()
    {
        var users = await dbContext.Users
            .AsNoTracking()
            .Include(user => user.Role)
            .OrderBy(user => user.UserId)
            .Select(user => new UserDto(
                user.UserId,
                user.Username,
                user.Email,
                user.RoleId,
                user.Role.RoleName,
                user.IsActive,
                user.IsLocked,
                user.FailedAttempts,
                user.CreatedAt,
                user.LastLogin
            ))
            .ToListAsync();

        return Ok(users);
    }
}
