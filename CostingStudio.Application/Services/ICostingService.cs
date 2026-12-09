using CostingStudio.Application.Contracts;

namespace CostingStudio.Application.Services;

public interface ICostingService {
    Task<CostingResponse> CalculateAsync(CalculateCostingRequest request, CancellationToken cancellationToken = default);
}