using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Infrastructure.Data;
using RestaurantPosSystem.Tests.Helpers;
using Shouldly;

namespace RestaurantPosSystem.Tests.Integration
{
  public class KitchenApiIntegrationTests
  {
    [Fact]
    public async Task OrderItemReady_ReturnsNotFound_WhenOrderItemDoesntExist()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.PutAsync("/api/kitchen/order-items/999/ready", null);

      response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task OrderItemReady_ReturnsOk_WhenOrderItemExists()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var seeder = new TestDataSeeder();

        await seeder.SeedOrders(db);
      }

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.PutAsync("/api/kitchen/order-items/3/ready", null);

      response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetPreparingItems_ReturnsOk_WhenOrderItemExists()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var seeder = new TestDataSeeder();

        await seeder.SeedOrders(db);
      }

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.GetAsync("/api/kitchen/order-items/preparing");

      response.StatusCode.ShouldBe(HttpStatusCode.OK);

      var items = await response.Content.ReadFromJsonAsync<IEnumerable<KitchenOrderDto>>();

      items.ShouldNotBeNull();
      items.ShouldNotBeEmpty();
    }
  }
}