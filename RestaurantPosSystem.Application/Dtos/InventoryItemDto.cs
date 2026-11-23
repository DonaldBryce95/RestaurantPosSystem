namespace RestaurantPosSystem.Application.Dtos
{
  public class InventoryItemDto
  {
    public int InventoryItemId { get; set; }

    public int MenuItemId { get; set; }

    public int StockQuantity { get; set; }

    public string MenuItemName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }
  }
}