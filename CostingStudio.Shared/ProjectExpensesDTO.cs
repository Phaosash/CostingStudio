namespace CostingStudio.Shared;

public class ProjectExpensesDTO {
    public decimal PurchasePrice { get; set; }
    public decimal MaterialsCost { get; set; }
    public decimal TransportCost { get; set; }
    public decimal PayRate { get; set; }
    public decimal WorkHours { get; set; }
    public decimal OverheadCost { get; set; }
}