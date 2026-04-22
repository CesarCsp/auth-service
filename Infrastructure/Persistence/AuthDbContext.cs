namespace AuthService.Infrastructure.Persistence;

using AuthService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

public class AuthDbContext : DbContext
{
    public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Permission> Permissions { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<UserAppRole> UserAppRoles { get; set; }
    public DbSet<Application> Applications { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ═══════════════════════════════════════════════════════════════════════
        // 📋 MAPEO: users
        // ═══════════════════════════════════════════════════════════════════════
        modelBuilder.Entity<User>()
            .ToTable("users")
            .HasKey(u => u.Id);

        modelBuilder.Entity<User>()
            .Property(u => u.Id)
            .HasColumnName("Id")
            .ValueGeneratedNever();

        modelBuilder.Entity<User>()
            .Property(u => u.UserId)
            .HasColumnName("UserId")
            .IsRequired();

        modelBuilder.Entity<User>()
            .Property(u => u.Email)
            .HasColumnName("Email")
            .IsRequired();

        modelBuilder.Entity<User>()
            .Property(u => u.PasswordHash)
            .HasColumnName("PasswordHash")
            .IsRequired();

        modelBuilder.Entity<User>()
            .Property(u => u.Active)
            .HasColumnName("Active");

        modelBuilder.Entity<User>()
            .Property(u => u.CreatedAt)
            .HasColumnName("CreatedAt");

        modelBuilder.Entity<User>()
            .Property(u => u.LastLogin)
            .HasColumnName("LastLogin");

        modelBuilder.Entity<User>()
            .HasIndex(u => u.UserId)
            .IsUnique()
            .HasDatabaseName("uk_user_business_id");

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique()
            .HasDatabaseName("uk_user_email");

        // ═══════════════════════════════════════════════════════════════════════
        // 📋 MAPEO: permissions
        // ═══════════════════════════════════════════════════════════════════════
        modelBuilder.Entity<Permission>()
            .ToTable("permissions")
            .HasKey(p => p.IdPermission);

        modelBuilder.Entity<Permission>()
            .Property(p => p.IdPermission)
            .HasColumnName("id_permission");

        modelBuilder.Entity<Permission>()
            .Property(p => p.IdRole)
            .HasColumnName("id_role");

        modelBuilder.Entity<Permission>()
            .Property(p => p.Code)
            .HasColumnName("code");

        modelBuilder.Entity<Permission>()
            .Property(p => p.PermissionName)
            .HasColumnName("permission_name");

        // ═══════════════════════════════════════════════════════════════════════
        // 📋 MAPEO: roles
        // ═══════════════════════════════════════════════════════════════════════
        modelBuilder.Entity<Role>()
            .ToTable("roles")
            .HasKey(r => r.IdRole);

        modelBuilder.Entity<Role>()
            .Property(r => r.IdRole)
            .HasColumnName("id_role");

        modelBuilder.Entity<Role>()
            .Property(r => r.IdApp)
            .HasColumnName("id_app");

        modelBuilder.Entity<Role>()
            .Property(r => r.Code)
            .HasColumnName("code");

        modelBuilder.Entity<Role>()
            .Property(r => r.RoleName)
            .HasColumnName("role_name");

        modelBuilder.Entity<Role>()
            .Property(r => r.Description)
            .HasColumnName("description");

        modelBuilder.Entity<Role>()
            .Property(r => r.IsActive)
            .HasColumnName("is_active");

        // ═══════════════════════════════════════════════════════════════════════
        // 📋 MAPEO: user_app_role
        // ═══════════════════════════════════════════════════════════════════════
        modelBuilder.Entity<UserAppRole>()
            .ToTable("user_app_role")
            .HasKey(uar => uar.IdUserAppRole);

        modelBuilder.Entity<UserAppRole>()
            .Property(uar => uar.IdUserAppRole)
            .HasColumnName("id_user_app_role");

        modelBuilder.Entity<UserAppRole>()
            .Property(uar => uar.IdUser)
            .HasColumnName("id_user");

        modelBuilder.Entity<UserAppRole>()
            .Property(uar => uar.IdApp)
            .HasColumnName("id_app");

        modelBuilder.Entity<UserAppRole>()
            .Property(uar => uar.IdRole)
            .HasColumnName("id_role");

        modelBuilder.Entity<UserAppRole>()
            .Property(uar => uar.IsActive)
            .HasColumnName("is_active");

        modelBuilder.Entity<UserAppRole>()
            .Property(uar => uar.AssignedAt)
            .HasColumnName("assigned_at");

        modelBuilder.Entity<UserAppRole>()
            .HasIndex(uar => new { uar.IdUser, uar.IdApp, uar.IdRole })
            .IsUnique()
            .HasDatabaseName("uk_user_app_role");

        // ═══════════════════════════════════════════════════════════════════════
        // 📋 MAPEO: applications
        // ═══════════════════════════════════════════════════════════════════════
        modelBuilder.Entity<Application>()
            .ToTable("applications")
            .HasKey(a => a.IdApp);

        modelBuilder.Entity<Application>()
            .Property(a => a.IdApp)
            .HasColumnName("id_app");

        modelBuilder.Entity<Application>()
            .Property(a => a.Code)
            .HasColumnName("code");

        modelBuilder.Entity<Application>()
            .Property(a => a.AppName)
            .HasColumnName("app_name");

        modelBuilder.Entity<Application>()
            .Property(a => a.Description)
            .HasColumnName("description");

        modelBuilder.Entity<Application>()
            .Property(a => a.Version)
            .HasColumnName("version");

        modelBuilder.Entity<Application>()
            .Property(a => a.IsActive)
            .HasColumnName("is_active");

        modelBuilder.Entity<Application>()
            .Property(a => a.CreatedAt)
            .HasColumnName("created_at");

        modelBuilder.Entity<Application>()
            .Property(a => a.UpdatedAt)
            .HasColumnName("updated_at");

        modelBuilder.Entity<Application>()
            .HasIndex(a => a.Code)
            .IsUnique()
            .HasDatabaseName("uk_app_code");
    }
}