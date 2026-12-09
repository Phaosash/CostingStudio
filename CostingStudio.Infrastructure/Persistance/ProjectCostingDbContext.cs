
using CostingStudio.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CostingStudio.Infrastructure.Persistance;

public class ProjectCostingDbContext : DbContext {
    public ProjectCostingDbContext(DbContextOptions<ProjectCostingDbContext> options) : base(options) { }

    public DbSet<CostCategory> CostCategories => Set<CostCategory>();

    protected override void OnModelCreating (ModelBuilder modelBuilder){
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CostCategory>(entity => {
            entity.ToTable("CostCategories");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name).IsRequired().HasMaxLength(80);

            entity.Property(x => x.Description).HasMaxLength(250);

            entity.Property(x => x.IsActive).IsRequired();

            entity.Property(x => x.IsSystemCategory).IsRequired();

            entity.HasIndex(x => x.Name).IsUnique();

            entity.HasData(
                new {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Name = "Purchase",
                    Description = "Initial purchase costs",
                    IsActive = true,
                    IsSystemCategory = true,
                    SortOrder = 1
                },
                new {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Name = "Materials",
                    Description = "Materials and supplies",
                    IsActive = true,
                    IsSystemCategory = true,
                    SortOrder = 2
                }, 
                new {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    Name = "Transport",
                    Description = "Transportation costs",
                    IsActive = true,
                    IsSystemCategory = true,
                    SortOrder = 3
                },
                new {
                    Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    Name = "Labour",
                    Description = "Labour and service costs",
                    IsActive = true,
                    IsSystemCategory = true,
                    SortOrder = 4
                },
                new {
                    Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                    Name = "Overheads",
                    Description = "General project overheads",
                    IsActive = true,
                    IsSystemCategory = true,
                    SortOrder = 5
                });
        });
    }
}