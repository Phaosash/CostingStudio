namespace CostingStudio.Application.Contracts;

public class CalculateCostingRequest {
    public string ProjectName { get; set; } = string.Empty;

    public decimal DesiredProfitMargin { get; set; }

    public decimal AskingPrice { get; set; }

    public List<CostLineRequest> CostItems { get; set; } = [];
}