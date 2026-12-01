namespace CostingStudio.PricingEngine.Classes;

public class PricingEngine (){
    private SalesDetailsManager _salesManager = new();
    private ProjectDetailsManager _projectManager = new();

    public decimal CalculateTotalExpenses (){
        decimal combinedLabour = Calculations.MultiplyTwoDecimals(_projectManager.GetLabourHours(), _projectManager.GetLabourRate());
        
        decimal[] expenses = [_projectManager.GetPurchasePrice(), _projectManager.GetMaterialCost(), _projectManager.GetTransportCost(), combinedLabour, _projectManager.GetOverheads()];

        return (Calculations.CalculateDecimalSum(expenses));
    }

    public decimal CalculateRecommendedSalesPrice (){
        decimal profitValue = Calculations.DivideTwoDecimals(_salesManager.GetTotalCost(), _projectManager.GetProfitMarkup());
        
        return (Calculations.AddTwoDecimals(_salesManager.GetTotalCost(), profitValue));
    }

    //  Test method to re-format and possibly delete
    private void TestInitialise (Guid id, string name, decimal[] values){
        int requiredArrayLength = 7;
        
        if (values.Length != requiredArrayLength){
            return;
        }

        _projectManager.SetProjectDetails(id, name, values[0], values[1], values[2], values[3], values[4], values[5], values[6]);
    }
}