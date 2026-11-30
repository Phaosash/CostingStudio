namespace CostingStudio.PricingEngine.Models;

public class ProjectDetailsDTO {
    public string ProjectName { get; set; } = string.Empty;
    public decimal PurchasePrice { get; set; }
    public decimal MaterialCost { get; set; }
    public decimal TransportCost { get; set; }
    public decimal LabourHours { get; set; }
    public decimal LabourRate { get; set; }
    public decimal OverheadCost { get; set; }
    public decimal ProfitMargin { get; set; }
    public decimal ProfitMarginValue { get; set; }
}