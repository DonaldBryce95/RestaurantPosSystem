using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Domain.Entities;
using RestaurantPosSystem.Infrastructure.Data;
using Shouldly;

namespace RestaurantPosSystem.Tests.Integration
{
  public class TablesApiIntegrationTests
  {
    [Fact]
    public async Task GetAllTables_ReturnsOk()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();

      var response = await client.GetAsync("/api/tables");

      response.StatusCode.ShouldBe(System.Net.HttpStatusCode.OK);

      var tables = await response.Content.ReadFromJsonAsync<List<TableDto>>();

      tables.ShouldNotBeNull();
      tables.Count.ShouldBe(8);
      tables[0].TableId.ShouldBe(1);
    }

    [Fact]
    public async Task GetTableById_ReturnsOk()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();

      var response = await client.GetAsync("/api/tables/1");

      response.StatusCode.ShouldBe(System.Net.HttpStatusCode.OK);

      var table = await response.Content.ReadFromJsonAsync<TableDto>();

      table.ShouldNotBeNull();
      table.TableId.ShouldBe(1);
    }

    [Fact]
    public async Task GetTableById_ReturnsNotFound()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();

      var response = await client.GetAsync("/api/tables/999");

      response.StatusCode.ShouldBe(System.Net.HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task AssignTable_ReturnsNotFound()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();

      var assignDto = new AssignTableDto
      {
        TableId = 999
      };

      var response = await client.PostAsJsonAsync("/api/tables", assignDto);

      response.StatusCode.ShouldBe(System.Net.HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task AssignTable_ReturnsOk()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();

      var assignDto = new AssignTableDto
      {
        TableId = 1
      };

      var response = await client.PostAsJsonAsync("/api/tables", assignDto);

      response.StatusCode.ShouldBe(System.Net.HttpStatusCode.OK);

      var table = await response.Content.ReadFromJsonAsync<OrderDto>();

      table.ShouldNotBeNull();
      table.TableId.ShouldBe(1);
      table.OrderId.ShouldBeGreaterThan(0);

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var assignedTable = await db.Tables.FirstOrDefaultAsync(t => t.TableId == 1);

        assignedTable.ShouldNotBeNull();
        assignedTable.TableStatus.ShouldBe(TableStatus.Occupied);
      }
    }

    [Fact]
    public async Task AssignTable_WhenTableAlreadyOccupied_ReturnsConflict()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();

      var assignDto1 = new AssignTableDto
      {
        TableId = 1
      };

      var assignDto2 = new AssignTableDto
      {
        TableId = 1
      };

      var response1 = await client.PostAsJsonAsync("/api/tables", assignDto1);
      var response2 = await client.PostAsJsonAsync("/api/tables", assignDto2);

      response1.StatusCode.ShouldBe(System.Net.HttpStatusCode.OK);
      response2.StatusCode.ShouldBe(System.Net.HttpStatusCode.Conflict);

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var orders = await db.Orders.Where(o => o.TableId == 1).ToListAsync();

        orders.Count.ShouldBe(1);
      }
    }
  }
}