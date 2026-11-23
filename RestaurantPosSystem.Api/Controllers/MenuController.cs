using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Application.Interfaces;

namespace RestaurantPosSystem.Api.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  [Authorize(Roles = "Admin,Waiter")]
  public class MenuController : ControllerBase
  {
    private readonly IMenuService _menuService;

    public MenuController(IMenuService menuService)
    {
      _menuService = menuService;
    }

    [HttpGet("categories")]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAllCategories()
    {
      var categories = await _menuService.GetAllCategoriesAsync();

      return Ok(categories);
    }

    [HttpGet("categories/{categoryId:int}/items")]
    public async Task<ActionResult<IEnumerable<MenuItemDto>>> GetMenuItemsByCategoryId(int categoryId)
    {
      var menuItems = await _menuService.GetMenuItemsByCategoryIdAsync(categoryId);

      if(menuItems == null)
      {
        return NotFound();
      }

      return Ok(menuItems);
    }
  }
}