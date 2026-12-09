using CostingStudio.Domain.Entities;

namespace CostingStudio.Application.Abstractions;

public interface ICostCategoryRepository {
    Task<IReadOnlyList<CostCategory>> GetActiveAsync (CancellationToken cancellationToken = default);
}