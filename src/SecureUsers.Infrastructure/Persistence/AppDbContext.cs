// using Microsoft.AspNetCore.Identity;
// using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
// using Microsoft.EntityFrameworkCore;
// using SecureUsers.Domain.Entities;
//
// namespace SecureUsers.Infrastructure.Persistence;
//
// public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
// {
//     public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
//
//     public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
//
//     protected override void OnModelCreating(ModelBuilder builder)
//     {
//         base.OnModelCreating(builder);
//
//         builder.Entity<ApplicationUser>(e =>
//         {
//             e.Property(x => x.Name).HasMaxLength(150);
//         });
//
//         builder.Entity<RefreshToken>(e =>
//         {
//             e.HasKey(x => x.Id);
//             e.Property(x => x.Token).IsRequired();
//             e.Property(x => x.UserId).IsRequired();
//             e.HasIndex(x => x.Token).IsUnique();
//         });
//     }
// }

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SecureUsers.Domain.Entities;

namespace SecureUsers.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configuración adicional para ApplicationUser
        builder.Entity<ApplicationUser>(e =>
        {
            e.Property(x => x.Name)
                .HasMaxLength(150);
        });

        // Configuración de RefreshToken (sin relación con usuario)
        builder.Entity<RefreshToken>(e =>
        {
            e.HasKey(x => x.Id);

            e.Property(x => x.Token)
                .IsRequired();

            // Si quieres asegurar unicidad del token
            e.HasIndex(x => x.Token)
                .IsUnique();

            // Opcional: marcar fechas como requeridas
            e.Property(x => x.CreatedAt)
                .IsRequired();

            e.Property(x => x.ExpiresAt)
                .IsRequired();
        });
    }
}
