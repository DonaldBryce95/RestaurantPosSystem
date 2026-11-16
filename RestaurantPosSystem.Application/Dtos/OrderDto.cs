using RestaurantPosSystem.Domain.Entities;

namespace RestaurantPosSystem.Application.Dtos
{
  public class OrderDto
  {
    public int OrderId { get; set; }

    public int TableId { get; set; }

    public OrderStatus OrderStatus { get; set; }

    public ICollection<OrderItemDto> OrderItems { get; set; } = new List<OrderItemDto>();
  }
}