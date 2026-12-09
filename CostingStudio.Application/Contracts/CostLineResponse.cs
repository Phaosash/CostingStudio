namespace CostingStudio.Application.Contracts;

public class CostLineResponse {
    public string CategoryName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal UnitCost { get; set; }

    public decimal TotalCost { get; set; }
}