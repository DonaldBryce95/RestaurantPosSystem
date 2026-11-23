using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Application.Interfaces;

namespace RestaurantPosSystem.Api.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  [Authorize(Roles = "Bartender,Admin")]
  public class BarController : ControllerBase
  {
    private readonly IBarService _barService;

    public BarController(IBarService barService)
    {
      _barService = barService;
    }

    [HttpGet("drinks/preparing")]
    public async Task<ActionResult<IEnumerable<KitchenOrderDto>>> GetAllPreparingDrinks()
    {
      var drinks = await _barService.GetAllPreparingDrinksAsync();

      return Ok(drinks);
    }

    [HttpPut("order-items/{orderItemId:int}/ready")]
    public async Task<ActionResult> MarkDrinksAsReady(int orderItemId)
    {
      var result = await _barService.PublishOrderItemReadyAsync(orderItemId);

      if(!result)
      {
        return NotFound();
      }

      return Ok();
    }
  }
}