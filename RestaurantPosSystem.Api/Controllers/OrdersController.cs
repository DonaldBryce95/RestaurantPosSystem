using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Application.Interfaces;

namespace RestaurantPosSystem.Api.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  [Authorize(Roles = "Admin,Waiter")]
  public class OrdersController : ControllerBase
  {
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
      _orderService = orderService;
    }

    [HttpPost("{orderId:int}/items/{menuItemId:int}")]
    public async Task<ActionResult<OrderDto>> AddOrderItemToOrder(int orderId, int menuItemId)
    {
      var addedItem = await _orderService.AddOrderItemToOrderAsync(orderId, menuItemId);

      if (addedItem == null)
      {
        return NotFound();
      }

      return Ok(addedItem);
    }

    [HttpGet("{orderId:int}")]
    public async Task<ActionResult<OrderDto>> GetOrderById(int orderId)
    {
      var order = await _orderService.GetOrderByOrderIdAsync(orderId);

      if (order == null)
      {
        return NotFound();
      }

      return Ok(order);
    }

    [HttpGet("table/{tableId:int}")]
    public async Task<ActionResult<OrderDto>> GetOrderByTableId(int tableId)
    {
      var order = await _orderService.GetOrderByTableIdAsync(tableId);

      if (order == null)
      {
        return NotFound();
      }

      return Ok(order);
    }

    [HttpPost("{orderId:int}/send-to-kitchen")]
    public async Task<ActionResult<OrderDto>> SendOrderItemsToKitchen(int orderId)
    {
      var order = await _orderService.SendOrderItemsToKitchenAsync(orderId);

      if (order == null)
      {
        return NotFound();
      }

      return Ok(order);
    }

    [HttpPut("order-items/{orderItemId:int}/served")]
    public async Task<ActionResult<OrderItemDto>> MarkOrderItemAsServed(int orderItemId)
    {
      var orderItem = await _orderService.MarkOrderItemAsServedAsync(orderItemId);

      if (orderItem == null)
      {
        return NotFound();
      }

      return Ok(orderItem);
    }

    [HttpPost("{orderId:int}/complete")]
    public async Task<ActionResult<PaymentDto>> CompleteOrder(int orderId)
    {
      var payment = await _orderService.CompleteOrderAsync(orderId);

      if (payment == null)
      {
        return NotFound();
      }

      return Ok(payment);
    }
  }
}