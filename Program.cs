using DummyData.Data;
using DummyData.Models;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using System.Security.Cryptography;
using System.Text;

LoadDotEnv(Path.Combine(Directory.GetCurrentDirectory(), ".env"));

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    SeedDatabase(dbContext);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

static void SeedDatabase(AppDbContext dbContext)
{
    dbContext.Database.EnsureCreated();

    if (!dbContext.Products.Any())
    {
        dbContext.Products.AddRange(
            new Product { Name = "Laptop Pro 14", Category = "Electronics", Price = 1299.99m, InStock = true },
            new Product { Name = "Mechanical Keyboard", Category = "Accessories", Price = 99.50m, InStock = true },
            new Product { Name = "Wireless Mouse", Category = "Accessories", Price = 45.00m, InStock = false }
        );
    }

    if (!dbContext.Roles.Any())
    {
        dbContext.Roles.AddRange(
            new Role { RoleName = "Admin", IsActive = true },
            new Role { RoleName = "User", IsActive = true }
        );
        dbContext.SaveChanges();
    }

    if (!dbContext.Users.Any())
    {
        var adminRoleId = dbContext.Roles
            .Where(role => role.RoleName == "Admin")
            .Select(role => role.RoleId)
            .First();

        var userRoleId = dbContext.Roles
            .Where(role => role.RoleName == "User")
            .Select(role => role.RoleId)
            .First();

        var (adminHash, adminSalt) = BuildPasswordHash("Admin123!");
        var (userHash, userSalt) = BuildPasswordHash("User123!");

        dbContext.Users.AddRange(
            new User
            {
                Username = "admin",
                Email = "admin@dummy.local",
                PasswordHash = adminHash,
                PasswordSalt = adminSalt,
                RoleId = adminRoleId,
                IsActive = true,
                IsLocked = false,
                FailedAttempts = 0
            },
            new User
            {
                Username = "johndoe",
                Email = "john@dummy.local",
                PasswordHash = userHash,
                PasswordSalt = userSalt,
                RoleId = userRoleId,
                IsActive = true,
                IsLocked = false,
                FailedAttempts = 0
            }
        );
    }

    dbContext.SaveChanges();
}

static (byte[] hash, byte[] salt) BuildPasswordHash(string password)
{
    var salt = SHA256.HashData(Encoding.UTF8.GetBytes($"salt::{password}"));
    var hash = SHA512.HashData(Encoding.UTF8.GetBytes($"{Convert.ToHexString(salt)}::{password}"));
    return (hash, salt);
}

static void LoadDotEnv(string filePath)
{
    if (!File.Exists(filePath))
    {
        return;
    }

    foreach (var rawLine in File.ReadAllLines(filePath))
    {
        var line = rawLine.Trim();
        if (string.IsNullOrWhiteSpace(line) || line.StartsWith('#'))
        {
            continue;
        }

        var separatorIndex = line.IndexOf('=');
        if (separatorIndex <= 0)
        {
            continue;
        }

        var key = line[..separatorIndex].Trim();
        var value = line[(separatorIndex + 1)..].Trim();

        if (value.StartsWith('"') && value.EndsWith('"') && value.Length >= 2)
        {
            value = value[1..^1];
        }

        if (value.StartsWith('\'') && value.EndsWith('\'') && value.Length >= 2)
        {
            value = value[1..^1];
        }

        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(key)))
        {
            Environment.SetEnvironmentVariable(key, value);
        }
    }
}
