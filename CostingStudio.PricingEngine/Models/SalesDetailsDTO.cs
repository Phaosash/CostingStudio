namespace CostingStudio.PricingEngine.Models;

public class SalesDetailsDTO {
    public decimal TotalCosts { get; set; }
    public decimal RecommendedPrice { get; set; }
    public decimal ActualProfit { get; set; }
    public decimal ActualMargin { get; set; }
}