namespace PartyStockApi.Models;

public class EventMaterial
{
    public string Id { get; set; }

    public DateTime RentedDate { get; set; }

    public DateTime? ReturnedDate { get; set; }

    // FK Event
    public int EventId { get; set; }

    public Event Event { get; set; } = null!;

    // FK MaterialItem
    public int MaterialItemId { get; set; }

    public MaterialItem MaterialItem { get; set; } = null!;
}