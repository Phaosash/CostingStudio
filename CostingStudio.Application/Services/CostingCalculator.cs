using CostingStudio.Application.Contracts;

namespace CostingStudio.Application.Services;

public class CostingCalculator : ICostingCalculator {
    private static decimal RoundMoney(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    public CostingResponse Calculate (CalculateCostingRequest request, IReadOnlyDictionary<Guid, string> categories){
        var results = request.CostItems.Select(item => {
            var total = RoundMoney(
                item.Quantity * item.UnitCost);

            return new CostLineResponse {
                CategoryName = categories[item.CategoryId],
                Description = item.Description.Trim(),
                Quantity = item.Quantity,
                UnitCost = item.UnitCost,
                TotalCost = total
            };
        }).ToList();

        var totalCosts = RoundMoney(results.Sum(x => x.TotalCost));

        var recommendedPrice = RoundMoney(totalCosts / (1 - request.DesiredProfitMargin / 100));

        var actualProfit = RoundMoney(request.AskingPrice - totalCosts);

        var actualMargin = request.AskingPrice > 0 ? Math.Round(actualProfit / request.AskingPrice * 100, 1, MidpointRounding.AwayFromZero) : 0;

        return new CostingResponse {
            ProjectName = request.ProjectName.Trim(),
            TotalCosts = totalCosts,
            DesiredProfitMargin = request.DesiredProfitMargin,
            RecommendedPrice = recommendedPrice,
            AskingPrice = RoundMoney(request.AskingPrice),
            ActualProfit = actualProfit,
            ActualMargin = actualMargin,
            CostItems = results
        };
    }
}