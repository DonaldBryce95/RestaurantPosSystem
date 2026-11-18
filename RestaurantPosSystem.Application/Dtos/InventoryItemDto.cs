namespace RestaurantPosSystem.Application.Dtos
{
  public class InventoryItemDto
  {
    public int InventoryItemId { get; set; }

    public int InventoryId { get; set; }

    public int MenuItemId { get; set; }

    public int StockQuantity { get; set; }
  }
}