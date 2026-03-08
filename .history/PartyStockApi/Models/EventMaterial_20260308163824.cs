namespace PartyStockApi.Models;

public class EventMaterial
{
    public string Id { get; set; }

    public DateTime RentedDate { get; set; }

    public DateTime? ReturnedDate { get; set; }

    public string EventId { get; set; }

    public Event Event { get; set; } = null!;

    public string MaterialItemId { get; set; }

    public MaterialItem MaterialItem { get; set; } = null!;
}