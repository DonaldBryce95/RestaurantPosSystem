namespace RestaurantPosSystem.Domain.Entities
{
  public class Table
  {
    public int TableId { get; set; }

    public TableStatus TableStatus { get; set; }

    public int Capacity { get; set; }

    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    
    public ICollection<Order> Orders { get; set; } = new List<Order>();
  }
}