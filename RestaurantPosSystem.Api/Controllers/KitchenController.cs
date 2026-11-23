using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Application.Interfaces;

namespace RestaurantPosSystem.Api.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  [Authorize(Roles = "Chef,Admin")]
  public class KitchenController : ControllerBase
  {
    private readonly IKitchenService _kitchenService;

    private readonly IOrderService _orderService;

    public KitchenController(IKitchenService kitchenService, IOrderService orderService)
    {
      _kitchenService = kitchenService;
      _orderService = orderService;
    }

    [HttpPut("order-items/{orderItemId:int}/ready")]
    public async Task<ActionResult> OrderItemReady(int orderItemId)
    {
      var result = await _orderService.PublishOrderItemReadyAsync(orderItemId);

      if (!result)
      {
        return NotFound();
      }

      return Ok();
    }

    [HttpGet("order-items/preparing")]
    public async Task<ActionResult<IEnumerable<KitchenOrderDto>>> GetPreparingItems()
    {
      var orderItems = await _kitchenService.GetAllPreparingOrderItemsAsync();

      return Ok(orderItems);
    }
  }
}