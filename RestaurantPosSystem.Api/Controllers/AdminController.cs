using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Application.Interfaces;
using RestaurantPosSystem.Domain.Entities;

namespace RestaurantPosSystem.Api.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  [Authorize(Roles = "Admin")]
  public class AdminController : ControllerBase
  {
    private readonly IMenuService _menuService;

    private readonly IInventoryService _inventoryService;

    private readonly ITableService _tableService;

    private readonly IAuthService _authService;

    public AdminController(IMenuService menuService, IInventoryService inventoryService, ITableService tableService, IAuthService authService)
    {
      _menuService = menuService;
      _inventoryService = inventoryService;
      _tableService = tableService;
      _authService = authService;
    }

    [HttpPost("employees")]
    public async Task<ActionResult> CreateEmployee(EmployeeCredentialDto employeeCredentialDto)
    {
      var employee = await _authService.CreateEmployeeAsync(employeeCredentialDto);

      if(!employee)
      {
        return BadRequest();
      }

      return StatusCode(StatusCodes.Status201Created);
    }

    [HttpPost("menuItems")]
    public async Task<ActionResult<MenuItemDto>> CreateMenuItem([FromBody] CreateMenuItemDto createMenuItemDto)
    {
      var menuItem = await _menuService.CreateMenuItemAsync(createMenuItemDto);

      return StatusCode(StatusCodes.Status201Created, menuItem);
    }

    [HttpPut("menuItems/{menuItemId}")]
    public async Task<ActionResult<MenuItemDto>> UpdateMenuItem(int menuItemId, [FromBody] UpdateMenuItemDto updateMenuItemDto)
    {
      var menuItem = await _menuService.UpdateMenuItemAsync(menuItemId, updateMenuItemDto);

      if(menuItem == null)
      {
        return NotFound();
      }

      return Ok(menuItem);
    }

    [HttpPut("menuItems/{menuItemId}/unavailable")]
    public async Task<ActionResult<MenuItemDto>> MarkMenuItemAsUnavailable(int menuItemId)
    {
      var menuItem = await _menuService.MarkMenuItemAsUnavailableAsync(menuItemId);

      if(menuItem == null)
      {
        return NotFound();
      }

      return Ok(menuItem);
    }

    [HttpPut("menuItems/{menuItemId}/available")]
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

    [HttpPost("table")]
    public async Task<ActionResult<TableDto>> CreateTable([FromBody] CreateTableDto createTableDto)
    {
      var table = await _tableService.CreateTableAsync(createTableDto);

      return CreatedAtAction(nameof(TablesController.GetTableById), "Tables", new { tableId = table.TableId}, table);
    }

    [HttpPut("table/{tableId}")]
    public async Task<ActionResult<TableDto>> UpdateTable(int tableId, [FromBody] UpdateTableDto updateTableDto)
    {
      var table = await _tableService.UpdateTableAsync(tableId, updateTableDto);

      if(table == null)
      {
        return NotFound();
      }

      return Ok(table);
    }

    [HttpDelete("table/{tableId}")]
    public async Task<ActionResult> DeleteTable(int tableId)
    {
      var result = await _tableService.DeleteTableAsync(tableId);

      if(!result)
      {
        return NotFound();
      }

      return NoContent();
    }

    [HttpGet("inventoryItems")]
    public async Task<ActionResult<IEnumerable<InventoryItemDto>>> GetInventoryItems()
    {
      var inventoryItems = await _inventoryService.GetAllInventoryItemsAsync();

      return Ok(inventoryItems);
    }

    [HttpPut("inventoryItems/{inventoryItemId}")]
    public async Task<ActionResult<InventoryItemDto>> UpdateInventoryItem(int inventoryItemId, [FromBody] UpdateInventoryItemDto updateInventoryItemDto)
    {
      var inventoryItem = await _inventoryService.UpdateInventoryItemAsync(inventoryItemId, updateInventoryItemDto);

      if(inventoryItem == null)
      {
        return NotFound();
      }

      return Ok(inventoryItem);
    }

    [HttpGet("inventoryItems/{inventoryItemId}")]
    public async Task<ActionResult<InventoryItemDto>> GetInventoryItem(int inventoryItemId)
    {
      var item = await _inventoryService.GetInventoryItemByIdAsync(inventoryItemId);

      if(item == null)
      {
        return NotFound();
      }

      return Ok(item);
    }

    [HttpDelete("inventoryItems/{inventoryItemId}")]
    public async Task<ActionResult> DeleteInventoryItem(int inventoryItemId)
    {
      var result = await _inventoryService.DeleteInventoryItemAsync(inventoryItemId);

      if (!result)
      {
        return NotFound();
      }

      return NoContent();
    }
  }
}