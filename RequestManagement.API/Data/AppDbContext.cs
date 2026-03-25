using Microsoft.EntityFrameworkCore;
using RequestManagement.API.Entities;

namespace RequestManagement.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Request> Requests => Set<Request>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Request>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Title)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(e => e.Description)
                  .HasMaxLength(500);

            entity.Property(e => e.RequesterName)
                  .IsRequired()
                  .HasMaxLength(100);

            // Store enums as strings in the database for readability
            entity.Property(e => e.Priority)
                  .HasConversion<string>()
                  .HasMaxLength(20);

            entity.Property(e => e.Status)
                  .HasConversion<string>()
                  .HasMaxLength(20);

            // Indexes for filter query performance
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.Priority);
            entity.HasIndex(e => e.RequesterName);
        });

        // Seed 30 dummy records
        modelBuilder.Entity<Request>().HasData(SeedData.GetRequests());
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Automatically set UpdatedAt for every modified Request on save
        foreach (var entry in ChangeTracker.Entries<Request>()
                     .Where(e => e.State == EntityState.Modified))
        {
            entry.Entity.UpdatedAt = DateTime.UtcNow;
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
