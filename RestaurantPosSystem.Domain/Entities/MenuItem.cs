namespace RestaurantPosSystem.Domain.Entities
{
  public class MenuItem
  {
    public int MenuItemId { get; set; }

    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public string MenuItemName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public int InventoryItemId { get; set; }

    public InventoryItem? InventoryItem { get; set; }

    public MenuItemStatus MenuItemStatus { get; set; } = MenuItemStatus.Available;
    
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
  }
}