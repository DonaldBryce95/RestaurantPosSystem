using Microsoft.AspNetCore.Mvc;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Application.Interfaces;
using RestaurantPosSystem.Domain.Entities;

namespace RestaurantPosSystem.Api.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  public class AdminController : ControllerBase
  {
    private readonly IMenuService _menuService;

    private readonly IInventoryService _inventoryService;

    public AdminController(IMenuService menuService, IInventoryService inventoryService)
    {
      _menuService = menuService;
      _inventoryService = inventoryService;
    }

    [HttpPost("menuItems")]
    public async Task<ActionResult<MenuItemDto>> CreateMenuItem([FromBody] CreateMenuItemDto createMenuItemDto)
    {
      var menuItem = await _menuService.CreateMenuItemAsync(createMenuItemDto);

      return StatusCode(StatusCodes.Status201Created, menuItem);
    }

    [HttpPut("menuitems/{menuItemId}")]
    public async Task<ActionResult<MenuItemDto>> UpdateMenuItem(int menuItemId, [FromBody] UpdateMenuItemDto updateMenuItemDto)
    {
      var menuItem = await _menuService.UpdateMenuItemAsync(menuItemId, updateMenuItemDto);

      if(menuItem == null)
      {
        return NotFound();
      }

      return Ok(menuItem);
    }

    [HttpPut("inventoryItems/{inventoryItemId}")]
    public async Task<ActionResult<InventoryItemDto>> UpdateStockQuantity(int inventoryItemId, [FromBody] UpdateStockQuantityDto updateStockQuantityDto)
    {
      var inventoryItem = await _inventoryService.UpdateStockQuantityAsync(inventoryItemId, updateStockQuantityDto);

      if(inventoryItem == null)
      {
        return NotFound();
      }

      return Ok(inventoryItem);
    }

    [HttpPut("menuItem/{menuItemId}/unavailable")]
    public async Task<ActionResult<MenuItemDto>> MarkMenuItemAsUnavailable(int menuItemId)
    {
      var menuItem = await _menuService.MarkMenuItemAsUnavailableAsync(menuItemId);

      if(menuItem == null)
      {
        return NotFound();
      }

      return Ok(menuItem);
    }

    [HttpPut("menuItem/{menuItemId}/available")]
    public async Task<ActionResult<MenuItemDto>> MarkMenuItemAsAvailable(int menuItemId)
    {
      var menuItem = await _menuService.MarkMenuItemAsAvailableAsync(menuItemId);

      if(menuItem == null)
      {
        return NotFound();
      }

      return Ok(menuItem);
    }

    [HttpPost("categories")]
    public async Task <ActionResult<CategoryDto>> CreateCategory(CreateCategoryDto createCategoryDto)
    {
      var category = await _menuService.CreateCategoryAsync(createCategoryDto);

      return StatusCode(StatusCodes.Status201Created, category);
    }

    [HttpPut("categories/{categoryId}")]
    public async Task<ActionResult<CategoryDto>> UpdateCategory(int categoryId, [FromBody]UpdateCategoryDto updateCategoryDto)
    {
      var category = await _menuService.UpdateCategoryAsync(categoryId, updateCategoryDto);

      if(category == null)
      {
        return NotFound();
      }

      return Ok(category);
    }

    [HttpDelete("categories/{categoryId}")]
    public async Task <ActionResult> DeleteCategory(int categoryId)
    {
      var result = await _menuService.DeleteCategoryAsync(categoryId);

      if(!result)
      {
        return NotFound();
      }

      return NoContent();
    }
  }
}