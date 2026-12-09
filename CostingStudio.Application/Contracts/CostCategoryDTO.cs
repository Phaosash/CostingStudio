namespace CostingStudio.Application.Contracts;

public record CostCategoryDto (Guid Id, string Name, string? Description, bool IsActive, bool IsSystemCategory, int SortOrder);

public record CreateCostCategoryRequest (string Name, string? Description);

public record UpdateCostCategoryRequest (string Name, string? Description);