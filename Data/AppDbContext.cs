using Microsoft.EntityFrameworkCore;
using DummyData.Models;

namespace DummyData.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("Roles", "dbo");
            entity.HasKey(role => role.RoleId);

            entity.Property(role => role.RoleId)
                .ValueGeneratedOnAdd();

            entity.Property(role => role.RoleName)
                .HasColumnType("varchar(50)")
                .IsRequired();

            entity.Property(role => role.IsActive)
                .HasDefaultValue(true)
                .IsRequired();

            entity.Property(role => role.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSDATETIME()")
                .ValueGeneratedOnAdd()
                .IsRequired();

            entity.HasAlternateKey(role => role.RoleName)
                .HasName("UQ_Roles_RoleName");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users", "dbo");
            entity.HasKey(user => user.UserId);

            entity.Property(user => user.UserId)
                .ValueGeneratedOnAdd();

            entity.Property(user => user.Username)
                .HasColumnType("varchar(50)")
                .IsRequired();

            entity.Property(user => user.Email)
                .HasColumnType("varchar(150)")
                .IsRequired();

            entity.Property(user => user.PasswordHash)
                .HasColumnType("varbinary(64)")
                .IsRequired();

            entity.Property(user => user.PasswordSalt)
                .HasColumnType("varbinary(32)")
                .IsRequired();

            entity.Property(user => user.IsActive)
                .HasDefaultValue(true)
                .IsRequired();

            entity.Property(user => user.IsLocked)
                .HasDefaultValue(false)
                .IsRequired();

            entity.Property(user => user.FailedAttempts)
                .HasDefaultValue(0)
                .IsRequired();

            entity.Property(user => user.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSDATETIME()")
                .ValueGeneratedOnAdd()
                .IsRequired();

            entity.Property(user => user.LastLogin)
                .HasColumnType("datetime2");

            entity.HasAlternateKey(user => user.Username)
                .HasName("UQ_Users_Username");

            entity.HasAlternateKey(user => user.Email)
                .HasName("UQ_Users_Email");

            entity.HasIndex(user => user.Email)
                .HasDatabaseName("IX_Users_Email");

            entity.HasIndex(user => user.Username)
                .HasDatabaseName("IX_Users_Username");

            entity.HasOne(user => user.Role)
                .WithMany(role => role.Users)
                .HasForeignKey(user => user.RoleId)
                .HasConstraintName("FK_Users_Role")
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
