namespace CostingStudio.Application.Contracts;

public class CostingResponse {
    public string ProjectName { get; set; } = string.Empty;

    public decimal TotalCosts { get; set; }

    public decimal DesiredProfitMargin { get; set; }

    public decimal RecommendedPrice { get; set; }

    public decimal AskingPrice { get; set; }

    public decimal ActualProfit { get; set; }

    public decimal ActualMargin { get; set; }

    public List<CostLineResponse> CostItems { get; set; } = [];
}