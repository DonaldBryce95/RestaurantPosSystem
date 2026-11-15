namespace RestaurantPosSystem.Domain.Entities
{
  public class Order
  {
    public int OrderId { get; set; }

    public int TableId { get; set; }

    public Table? Table { get; set; }

    public OrderStatus OrderStatus { get; set; } = OrderStatus.Open;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
  }
}