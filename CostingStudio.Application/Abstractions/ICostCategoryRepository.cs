using CostingStudio.Domain.Entities;

namespace CostingStudio.Application.Abstractions;

public interface ICostCategoryRepository {
    Task<IReadOnlyList<CostCategory>> GetActiveAsync(CancellationToken cancellationToken = default);
    
    Task<CostCategory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> NameExistsAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);

    Task AddAsync(CostCategory category, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}