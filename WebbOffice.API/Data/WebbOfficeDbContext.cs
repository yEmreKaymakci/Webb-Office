using Microsoft.EntityFrameworkCore;
using WebbOffice.API.Models;

namespace WebbOffice.API.Data;

/// <summary>
/// Entity Framework Core DbContext for the WebbOffice application.
/// Connects to a MySQL database via Pomelo provider.
/// </summary>
public class WebbOfficeDbContext(DbContextOptions<WebbOfficeDbContext> options) : DbContext(options)
{
    /// <summary>All persisted documents.</summary>
    public DbSet<SavedDocument> SavedDocuments => Set<SavedDocument>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<SavedDocument>(entity =>
        {
            entity.ToTable("SavedDocuments");

            // Explicitly set the column names to match the SQL script
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateTime).HasColumnName("datetime");
            entity.Property(e => e.Data).HasColumnName("data");
        });
    }
}
