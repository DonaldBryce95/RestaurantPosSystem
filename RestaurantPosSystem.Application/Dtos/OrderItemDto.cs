using RestaurantPosSystem.Domain.Entities;

namespace RestaurantPosSystem.Application.Dtos
{
  public class OrderItemDto
  {
    public int OrderItemId { get; set; }

    public int OrderId { get; set; }

    public int MenuItemId { get; set; }

    public string MenuItemName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public OrderItemStatus OrderItemStatus { get; set; }

  }
}