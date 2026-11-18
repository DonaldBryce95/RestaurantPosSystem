using System.ComponentModel.DataAnnotations;

namespace RestaurantPosSystem.Application.Dtos
{
  public class UpdateStockQuantityDto
  {
    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }
  }
}