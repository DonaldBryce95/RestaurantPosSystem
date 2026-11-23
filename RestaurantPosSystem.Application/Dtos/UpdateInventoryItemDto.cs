using System.ComponentModel.DataAnnotations;

namespace RestaurantPosSystem.Application.Dtos
{
  public class UpdateInventoryItemDto
  {
    [Required]
    [StringLength(30, MinimumLength = 2)]
    public string MenuItemName { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999.99")]
    public decimal UnitPrice { get; set; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }
  }
}