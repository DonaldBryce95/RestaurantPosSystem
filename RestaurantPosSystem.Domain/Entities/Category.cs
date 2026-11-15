namespace RestaurantPosSystem.Domain.Entities
{
  public class Category
  {
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;
    
    public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
  }
}