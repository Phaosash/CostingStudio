namespace CostingStudio.Domain.Entities;

public class CostCategory {
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }
    public bool IsSystemCategory { get; private set; }
    public int SortOrder { get; private set; }

    private CostCategory (){ }

    public CostCategory (string name, string? description, bool isSystemCategory, int sortOrder = 0){
        SetName(name);

        Id = Guid.NewGuid();
        Description = description;
        IsActive = true;
        IsSystemCategory = isSystemCategory;
        SortOrder = sortOrder;
    }

    public void Rename (string name){
        SetName(name);
    }

    public void UpdateDescription (string? description){
        Description = description?.Trim();
    }

    public void Deactivate (){
        IsActive = false;
    }

    public void Activate (){
        IsActive = true;
    }

    private void SetName (string name){
        int maxLength = 80;

        if (string.IsNullOrWhiteSpace(name)){
            throw new ArgumentException("Name cannot be empty or whitespace.", nameof(name));
        }

        if (name.Trim().Length > maxLength){
            throw new ArgumentException($"Name cannot exceed {maxLength} characters.", nameof(name));
        }

        Name = name.Trim();
    }
}