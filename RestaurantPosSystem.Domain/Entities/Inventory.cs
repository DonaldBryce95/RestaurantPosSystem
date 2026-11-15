namespace RestaurantPosSystem.Domain.Entities
{
  public class Inventory
  {
    public int InventoryId { get; set; }

    public ICollection<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();
  }
}