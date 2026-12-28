using GameVault.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Game> Games => Set<Game>();
    public DbSet<Platform> Platforms => Set<Platform>();
    public DbSet<LibraryEntry> LibraryEntries => Set<LibraryEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Game>(e =>
        {
           e.Property(g => g.Title).IsRequired().HasMaxLength(150); 
           e.Property(g => g.Genre).IsRequired().HasMaxLength(50);
           e.HasIndex(g => g.Title).IsUnique();

           e.HasMany(g => g.Platforms)
                .WithMany(p => p.Games);
        });

        modelBuilder.Entity<Platform>(e =>
        {
            e.Property(p => p.Name).IsRequired().HasMaxLength(50);
            e.HasIndex(p => p.Name).IsUnique();
        });

        modelBuilder.Entity<LibraryEntry>(e =>
        {
            e.Property(l => l.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(l => l.HoursPlayed).HasPrecision(7, 1);

            e.HasOne(l => l.Game)
                .WithMany(g => g.LibraryEntries)
                .HasForeignKey(l => l.GameId)
                .OnDelete(DeleteBehavior.Restrict);
            
            e.HasOne(l => l.Platform)
                .WithMany()
                .HasForeignKey(l => l.PlatformId)
                .OnDelete(DeleteBehavior.Restrict);
            
            e.HasIndex(l => new { l.GameId, l.PlatformId }).IsUnique();
        });
    }
}