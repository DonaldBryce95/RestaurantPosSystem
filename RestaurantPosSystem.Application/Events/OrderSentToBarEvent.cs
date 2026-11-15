namespace RestaurantPosSystem.Application.Events
{
  public class OrderSentToBarEvent
  {
    public int OrderId { get; set; }
    public int TableId { get; set; }

    public List<KitchenOrderItemEvent> Items { get; set; } = new();
  }
}