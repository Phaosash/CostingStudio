using CostingStudio.Application.Abstractions;
using CostingStudio.Application.Contracts;

namespace CostingStudio.Application.Services;

public class CostingService(ICostingCalculator calculator, ICostCategoryRepository repository) : ICostingService {
    private readonly ICostingCalculator _calculator = calculator;
    private readonly ICostCategoryRepository _repository = repository;

    public async Task<CostingResponse> CalculateAsync (CalculateCostingRequest request, CancellationToken cancellationToken = default){
        ValidateRequest(request);

        var categories = await _repository.GetActiveAsync(cancellationToken);

        var categoryLookup = categories.ToDictionary(x => x.Id, x => x.Name);

        foreach (var item in request.CostItems){
            if (!categoryLookup.ContainsKey(item.CategoryId)){
                throw new ArgumentException($"Invalid or inactive cost category: {item.CategoryId}");
            }
        }

        return _calculator.Calculate(request, categoryLookup);
    }

    private static void ValidateRequest(CalculateCostingRequest request){
        if (string.IsNullOrWhiteSpace(request.ProjectName)) { 
            throw new ArgumentException("Project name is required.");
        }

        if (request.ProjectName.Trim().Length > 150) { 
            throw new ArgumentException("Project name is too long.");
        }

        if (request.DesiredProfitMargin < 0 || request.DesiredProfitMargin >= 100){
            throw new ArgumentException("Profit margin must be between 0 and 100.");
        }
            

        if (request.AskingPrice < 0){
            throw new ArgumentException("Asking price cannot be negative.");
        }
            

        if (request.CostItems is null || request.CostItems.Count == 0){
            throw new ArgumentException("At least one cost item is required.");
        }
            

        if (request.CostItems.Count > 500){
            throw new ArgumentException("A maximum of 500 cost items is allowed.");
        }
            

        foreach (var item in request.CostItems){
            if (item.CategoryId == Guid.Empty){
                throw new ArgumentException("A valid category is required.");
            }
                

            if (string.IsNullOrWhiteSpace(item.Description)){
                throw new ArgumentException("Cost description is required.");
            }
                

            if (item.Description.Trim().Length > 200){
                throw new ArgumentException("Cost description is too long.");
            }

            if (item.Quantity <= 0){
                throw new ArgumentException("Quantity must be greater than zero.");
            }
                

            if (item.UnitCost < 0){
                throw new ArgumentException("Unit cost cannot be negative.");
            }
        }
    }
}