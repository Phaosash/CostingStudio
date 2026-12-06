using Calculations;
using CostingStudio.Shared;

namespace CostingStudio.Managers;

public class ProjectManager (ProjectDetailsDTO projectDetails){
    private readonly ProjectDetailsDTO _projectDetails = projectDetails;
    
    public void SetProjectExpenses (){
        _projectDetails.ProjectSubtotals.TotalExpenses = CalculateProjectExpenses();
    }

    private decimal CalculateProjectExpenses (){
        decimal[] expenses = [_projectDetails.ProjectExpenses.PurchasePrice, _projectDetails.ProjectExpenses.MaterialsCost, _projectDetails.ProjectExpenses.TransportCost, _projectDetails.ProjectExpenses.OverheadCost, _projectDetails.ProjectSubtotals.TotalLaborCosts];

        return DecimalCalculations.CalculateDecimalSum(expenses);
    }

    public void SetLaborCosts (){
        decimal laborCosts = DecimalCalculations.MultiplyTwoDecimals(_projectDetails.ProjectExpenses.PayRate, _projectDetails.ProjectExpenses.WorkHours);

        _projectDetails.ProjectSubtotals.TotalLaborCosts = laborCosts;
    }

    public decimal GetProjectExpenses (){
        return _projectDetails.ProjectSubtotals.TotalExpenses;
    }

    public void SetProjectMarkupValue (){
        _projectDetails.ProjectSubtotals.MarkupValue = CalculateProjectMarkupValue();
    }

    private decimal CalculateProjectMarkupValue (){
        decimal markupValue = DecimalCalculations.MultiplyTwoDecimals(_projectDetails.ProjectSalesDetails.ProfitMargin, _projectDetails.ProjectSubtotals.TotalExpenses);
        
        return markupValue;
    }

    public void SetRecommendedSalesPrice (){
        _projectDetails.ProjectSubtotals.RecommendedSalesPrice = CalculateRecommendedSalesPrice();
    }

    private decimal CalculateRecommendedSalesPrice (){
        decimal salesPrice = DecimalCalculations.AddTwoDecimals(_projectDetails.ProjectSubtotals.TotalExpenses, _projectDetails.ProjectSubtotals.MarkupValue);

        return salesPrice;
    }
}