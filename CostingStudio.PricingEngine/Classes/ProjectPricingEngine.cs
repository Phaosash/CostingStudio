using CostingStudio.PricingEngine.Models;

namespace CostingStudio.PricingEngine.Classes;

public class ProjectPricingEngine (ProjectDetailsDTO projectDetails){
    private ProjectDetailsDTO _projectDetails = projectDetails;
    private SalesDetailsDTO _salesDetails = new();

    //  This method is used to get the recommended sales price for the project.
    public decimal GetRecommendedSalesPrice (){
        return _salesDetails.RecommendedPrice;
    }

    //  This method is used to set the recommended sales price for the project.
    public void SetRecommendedSalesPrice (){
        try {
            decimal salePrice = CalculateTotalExpenses();

            _salesDetails.RecommendedPrice = salePrice;
        } catch (Exception ex) {
            throw new Exception($"Error calculating recommended sales price: {ex.Message}");
        }
    }

    //  This method is used to get the actual amount of profit earned from the project.
    public decimal GetActualProfit (){
        return _salesDetails.ActualProfit;    
    }

    //  This method is used to set the actual amount of profit that will be earnt from
    //  the project
    public void SetActualProfitAmount (){
        try {
            decimal expenseAmount = CalculateTotalExpenses();

            if (expenseAmount != -1){
                _salesDetails.ActualProfit = (_salesDetails.RecommendedPrice - expenseAmount);
            } else {
                _salesDetails.ActualProfit = 0;
            }

        } catch (Exception e) {
            throw new Exception($"Error setting the profit amount: {e.Message}");
        }
    }

    //  This method is used to calculate the total of the expenses for the project.
    private decimal CalculateTotalExpenses (){
        try {
            decimal returnValue = (_projectDetails.PurchasePrice + _projectDetails.MaterialCost + _projectDetails.TransportCost + (_projectDetails.LabourHours * _projectDetails.LabourRate) + _projectDetails.OverheadCost);

            return returnValue;
        } catch (Exception e){
            throw new Exception($"Error calculating the total expenses: {e.Message}");
        }
    }
}