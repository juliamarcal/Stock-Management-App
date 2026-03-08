namespace MyAPartyStockApipp.Models;

public class EventMaterial
{
    public int Id { get; set; }

    public DateTime RentedDate { get; set; }

    public DateTime? ReturnedDate { get; set; }

    public int EventId { get; set; }

    public Event Event { get; set; } = null!;

    public int MaterialItemId { get; set; }

    public MaterialItem MaterialItem { get; set; } = null!;
}