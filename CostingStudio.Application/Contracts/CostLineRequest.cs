namespace CostingStudio.Application.Contracts;

public class CostLineRequest {
    public Guid CategoryId { get; set; }

    public string Description { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal UnitCost { get; set; }
}