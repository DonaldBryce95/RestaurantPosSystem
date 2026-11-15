namespace RestaurantPosSystem.Application.Dtos
{
  public class PaymentDto
  {
    public int OrderId { get; set; }

    public decimal Total { get; set; }
  }
}