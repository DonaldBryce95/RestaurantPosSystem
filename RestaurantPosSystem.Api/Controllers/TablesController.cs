using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Application.Interfaces;

namespace RestaurantPosSystem.Api.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  [Authorize(Roles = "Admin,Waiter")]
  public class TablesController : ControllerBase
  {
    private readonly ITableService _tableService;

    public TablesController(ITableService tableService)
    {
      _tableService = tableService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TableDto>>> GetAllTables()
    {
      var tables = await _tableService.GetAllTablesAsync();

      return Ok(tables);
    }

    [HttpGet("{tableId:int}")]
    public async Task<ActionResult<TableDto>> GetTableById(int tableId)
    {
      var table = await _tableService.GetTableByTableIdAsync(tableId);

      if (table == null)
      {
        return NotFound();
      }

      return Ok(table);
    }

    [HttpPost]
    public async Task<ActionResult<OrderDto>> AssignTable([FromBody] AssignTableDto assignTableDto)
    {
      var table = await _tableService.AssignTableAsync(assignTableDto.TableId);

      if (table == null)
      {
        return NotFound();
      }

      return Ok(table);
    }
  }
}