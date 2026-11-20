using System.ComponentModel.DataAnnotations;

namespace RestaurantPosSystem.Application.Dtos
{
  public class CreateCategoryDto
  {
    [Required]
    [StringLength(30, MinimumLength = 2)]
    public string CategoryName { get; set; } = string.Empty;
  }
}