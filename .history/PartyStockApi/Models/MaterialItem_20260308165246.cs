namespace PartyStockApi.Models;

public class MaterialItem
{
    public sintg Id { get; set; }

    public string MaterialTypeId { get; set; }

    public MaterialType MaterialType { get; set; } = null!;

    public string Status { get; set; } = "Available";

    public List<EventMaterial> EventMaterials { get; set; } = new();
}