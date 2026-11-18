using RestaurantPosSystem.Domain.Entities;

namespace RestaurantPosSystem.Application.Dtos
{
  public class MenuItemDto
  {
    public int MenuItemId { get; set; }

    public string MenuItemName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public int AvailableStock { get; set; }

    public int StockQuantity { get; set; }

    public MenuItemStatus MenuItemStatus { get; set; }
  }
}