using CostingStudio.PricingEngine.Models;

namespace CostingStudio.PricingEngine.Classes;

public class SalesDetailsManager {
    private readonly SalesDetailsDTO _salesDetails;

    public SalesDetailsManager (){
        _salesDetails = new();
    }

    public void SetSalesDetails (decimal costs, decimal recPrice, decimal actualProfit){
        _salesDetails.TotalCosts = costs;
        _salesDetails.RecommendedPrice = recPrice;
        _salesDetails.ActualProfit = actualProfit;
    }

    public decimal GetTotalCost (){
        return _salesDetails.TotalCosts;
    }

    public decimal GetRecommendedPrice (){
        return _salesDetails.RecommendedPrice;
    }

    public decimal GetActualProfitAmount (){
        return _salesDetails.ActualProfit;
    }
}