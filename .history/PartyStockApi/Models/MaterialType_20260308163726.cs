namespace PartyStockApi.Models;

public class MaterialType
{
    public string Id { get; set; }

    public string Name { get; set; } = "";

    public string? Photo { get; set; }

    public string? Description { get; set; }

    public string? Category { get; set; }

    public List<MaterialItem> MaterialItems { get; set; } = new();
}