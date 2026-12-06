namespace CostingStudio.Shared;

public class ProjectDetailsDTO {
    public Guid ProjectID { get; set; }
    public string ProjectName { get; set;} = string.Empty;
    public ProjectExpensesDTO ProjectExpenses { get; set; } = new ProjectExpensesDTO();
    public SalesDetailsDTO ProjectSalesDetails { get; set; } = new SalesDetailsDTO();
    public ProjectSubtotalsDTO ProjectSubtotals { get; set; } = new ProjectSubtotalsDTO();
}