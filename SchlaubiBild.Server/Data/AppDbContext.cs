using Microsoft.EntityFrameworkCore;
using SchlaubiBild.Server.Users;

namespace SchlaubiBild.Server.Data;

/// <summary>
/// EF Core database context for users, their local login credentials, and refresh tokens.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// <summary>User accounts.</summary>
    public DbSet<User> Users => Set<User>();

    /// <summary>Local email/password login credentials.</summary>
    public DbSet<LocalCredential> LocalCredentials => Set<LocalCredential>();

    /// <summary>Issued refresh tokens, including expired and revoked ones.</summary>
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(user => user.Id);
            entity.Property(user => user.Name).IsRequired().HasMaxLength(200);
        });

        modelBuilder.Entity<LocalCredential>(entity =>
        {
            entity.HasKey(credential => credential.UserId);
            entity.Property(credential => credential.Email).IsRequired().HasMaxLength(320);
            entity.HasIndex(credential => credential.Email).IsUnique();
            entity.Property(credential => credential.PasswordHash).IsRequired();
            entity.HasOne(credential => credential.User)
                .WithOne(user => user.LocalCredential)
                .HasForeignKey<LocalCredential>(credential => credential.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(token => token.Id);
            entity.Property(token => token.TokenHash).IsRequired();
            entity.HasIndex(token => token.TokenHash).IsUnique();
            entity.HasIndex(token => token.UserId);
            entity.HasOne(token => token.User)
                .WithMany(user => user.RefreshTokens)
                .HasForeignKey(token => token.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        base.OnModelCreating(modelBuilder);
    }
}
