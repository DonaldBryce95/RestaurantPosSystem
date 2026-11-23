using System.ComponentModel.DataAnnotations;

namespace RestaurantPosSystem.Application.Dtos
{
  public class UpdateTableDto
  {
    [Range(1, 25)]
    public int Capacity { get; set; }
  }
}