using RestaurantPosSystem.Domain.Entities;

namespace RestaurantPosSystem.Application.Dtos
{
  public class TableDto
  {
    public int TableId { get; set; }

    public int Capacity { get; set; }

    public TableStatus TableStatus { get; set; }
  }
}