using CostingStudio.Application.Contracts;

namespace CostingStudio.Application.Services;

public interface ICostingCalculator {
    CostingResponse Calculate (CalculateCostingRequest request, IReadOnlyDictionary<Guid, string> categories);
}