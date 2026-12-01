namespace CostingStudio.PricingEngine.Classes;

public class Calculations {
    public static decimal AddTwoDecimals (decimal a, decimal b){
        return (a + b);            
    }

    public static decimal MultiplyTwoDecimals (decimal a, decimal b){
        return (a * b);
    }

    public static decimal SubtractTwoDecimals (decimal a, decimal b){
        return (a - b);
    }

    public static decimal CalculateDecimalSum(decimal[] decimals){
        return decimals.Sum();
    }

    public static decimal DivideTwoDecimals (decimal a, decimal b){
        return (a / b);
    }
}