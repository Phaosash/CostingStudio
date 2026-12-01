using CostingStudio.PricingEngine.Models;

namespace CostingStudio.PricingEngine.Classes;

public class ProjectDetailsManager {
    private readonly ProjectDetailsDTO _projectDetails;

    public ProjectDetailsManager (){
        _projectDetails = new();
    }

    public void SetProjectDetails (Guid id, string name, decimal purchasePrice, decimal materialCost, decimal transportCost, decimal labourHours, decimal HourlyRate, decimal overheads, decimal profitMarkup){
        _projectDetails.ProjectID = id;
        _projectDetails.ProjectName = name;
        _projectDetails.PurchasePrice = purchasePrice;
        _projectDetails.MaterialCost = materialCost;
        _projectDetails.TransportCost = transportCost;
        _projectDetails.LabourHours = labourHours;
        _projectDetails.LabourRate = HourlyRate;
        _projectDetails.OverheadCost = overheads;
        _projectDetails.ProfitMargin = profitMarkup;
    }

    public Guid GetProjectID (){
        return _projectDetails.ProjectID;    
    }

    public string GetProjectName (){
        return _projectDetails.ProjectName;
    }

    public decimal GetPurchasePrice (){
        return _projectDetails.PurchasePrice;
    }

    public decimal GetMaterialCost (){
        return _projectDetails.MaterialCost;
    }

    public decimal GetTransportCost (){
        return _projectDetails.TransportCost;
    }

    public decimal GetLabourHours (){
        return _projectDetails.LabourHours;
    }

    public decimal GetLabourRate (){
        return _projectDetails.LabourRate;
    }

    public decimal GetOverheads (){
        return _projectDetails.OverheadCost;
    }

    public decimal GetProfitMarkup (){
        return _projectDetails.ProfitMargin;
    }
}