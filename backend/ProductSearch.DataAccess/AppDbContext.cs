using Microsoft.EntityFrameworkCore;
using ProductSearch.Domain.Entities;

namespace ProductSearch.DataAccess;

/// <summary>
/// The EF Core database context (code-first).
/// Tables are described in the EntityConfigurations folder.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Turns on the pgvector extension in PostgreSQL ("CREATE EXTENSION vector").
        modelBuilder.HasPostgresExtension("vector");

        // Loads every IEntityTypeConfiguration class from this project.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
