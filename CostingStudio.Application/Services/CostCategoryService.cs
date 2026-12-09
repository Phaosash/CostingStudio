using CostingStudio.Application.Abstractions;
using CostingStudio.Application.Contracts;
using CostingStudio.Domain.Entities;

namespace CostingStudio.Application.Services;

public class CostCategoryService (ICostCategoryRepository repository){
    private readonly ICostCategoryRepository _repository = repository;

    public async Task<IReadOnlyList<CostCategoryDto>> GetAllAsync (CancellationToken cancellationToken = default){
        var categories = await _repository.GetActiveAsync(cancellationToken);

        return categories.Select(Map).ToList();
    }

    public async Task<CostCategoryDto> CreateAsync (CreateCostCategoryRequest request, CancellationToken cancellationToken = default){
        if (await _repository.NameExistsAsync(request.Name, null, cancellationToken)){
            throw new ArgumentException("A category with this name already exists.");
        }

        var category = new CostCategory(request.Name, request.Description, false, 0);

        await _repository.AddAsync(category, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return Map(category);
    }

    public async Task<CostCategoryDto?> UpdateAsync (Guid id, UpdateCostCategoryRequest request, CancellationToken cancellationToken = default){
        var category = await _repository.GetByIdAsync(id, cancellationToken);

        if (category is null){
            return null;
        }

        if (await _repository.NameExistsAsync(request.Name, id, cancellationToken)){
            throw new ArgumentException("A category with this name already exists.");
        }

        category.Rename(request.Name);
        category.UpdateDescription(request.Description);

        await _repository.SaveChangesAsync(cancellationToken);

        return Map(category);
    }

    public async Task<bool> DeactivateAsync (Guid id, CancellationToken cancellationToken = default){
        var category = await _repository.GetByIdAsync(id, cancellationToken);

        if (category is null){
            return false;
        }

        category.Deactivate();

        await _repository.SaveChangesAsync(cancellationToken);

        return true;
    }

    private static CostCategoryDto Map (CostCategory category){
        return new CostCategoryDto(
            category.Id,
            category.Name,
            category.Description,
            category.IsActive,
            category.IsSystemCategory,
            category.SortOrder);
    }
}