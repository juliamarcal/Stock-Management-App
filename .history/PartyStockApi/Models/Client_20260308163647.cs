namespace PartyStockApi.Models;

public class Client
{
    public string Id { get; set; }

    public string Name { get; set; } = "";

    public string Phone { get; set; } = "";

    public string? Notes { get; set; }

    // Navigation property
    public List<Event> Events { get; set; } = new();
}