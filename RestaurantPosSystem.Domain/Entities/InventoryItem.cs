namespace RestaurantPosSystem.Domain.Entities
{
  public class InventoryItem
  {
    public int InventoryItemId { get; set; }

    public int InventoryId { get; set; }

    public Inventory? Inventory { get; set; }

    public int MenuItemId { get; set; }

    public MenuItem? MenuItem { get; set; }

    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public int StockQuantity { get; set; }
  }
}