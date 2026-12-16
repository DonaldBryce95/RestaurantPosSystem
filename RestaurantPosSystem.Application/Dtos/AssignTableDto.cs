using System.ComponentModel.DataAnnotations;

namespace RestaurantPosSystem.Application.Dtos
{
  public class AssignTableDto
  {
    [Range(1, int.MaxValue)]
    public int TableId { get; set; }
  }
}