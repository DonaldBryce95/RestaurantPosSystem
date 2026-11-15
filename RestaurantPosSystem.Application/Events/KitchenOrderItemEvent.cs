namespace RestaurantPosSystem.Application.Events
{
  public class KitchenOrderItemEvent
  {
    public int MenuItemId { get; set; }

    public string MenuItemName { get; set; } = string.Empty;

    public int Quantity { get; set; }
    
    public decimal UnitPrice { get; set; }
  }
}