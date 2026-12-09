using CostingStudio.Application.Abstractions;
using CostingStudio.Domain.Entities;
using CostingStudio.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace CostingStudio.Infrastructure.Repositories;

public class CostCategoryRepository(ProjectCostingDbContext context) : ICostCategoryRepository {
    private readonly ProjectCostingDbContext _context = context;

    public async Task<IReadOnlyList<CostCategory>> GetActiveAsync (CancellationToken cancellationToken = default){
        return await _context.CostCategories.AsNoTracking().Where(x => x.IsActive).OrderBy(x => x.SortOrder).ThenBy(x => x.Name).ToListAsync(cancellationToken);
    }

    public async Task<CostCategory?> GetByIdAsync (Guid id, CancellationToken cancellationToken = default){
        return await _context.CostCategories.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<bool> NameExistsAsync (string name, Guid? excludeId = null, CancellationToken cancellationToken = default){
        var normalizedName = name.Trim().ToUpper();

        return await _context.CostCategories.AnyAsync(x => x.Name.ToUpper() == normalizedName && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }

    public async Task AddAsync (CostCategory category, CancellationToken cancellationToken = default){
        await _context.CostCategories.AddAsync(
            category, cancellationToken);
    }

    public async Task SaveChangesAsync (CancellationToken cancellationToken = default){
        await _context.SaveChangesAsync(cancellationToken);
    }
}