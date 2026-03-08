namespace PartyStockApi.Models;

public class Event
{
    public string Id { get; set; }

    public string Name { get; set; } = "";

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public string Location { get; set; } = "";

    // Foreign Key
    public string ClientId { get; set; }

    // Navigation property
    public Client Client { get; set; } = null!;

    public List<EventMaterial> EventMaterials { get; set; } = new();
}