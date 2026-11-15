namespace RestaurantPosSystem.Application.Events
{
  public class OrderSentToKitchenEvent
  {
    public int OrderId { get; set; }
    public int TableId { get; set; }

    public List<KitchenOrderItemEvent> Items { get; set; } = new();
  }
}