namespace RestaurantPosSystem.Application.Dtos
{
  public class KitchenOrderDto
  {
    public int OrderId { get; set; }

    public int TableId { get; set; }

    public ICollection<OrderItemDto> OrderItems { get; set; } = new List<OrderItemDto>();
  }
}