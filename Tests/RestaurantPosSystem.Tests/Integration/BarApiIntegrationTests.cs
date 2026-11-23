using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Infrastructure.Data;
using RestaurantPosSystem.Tests.Helpers;
using Shouldly;

namespace RestaurantPosSystem.Tests.Integration
{
  public class BarApiIntegrationTests
  {
    [Fact]
    public async Task GetAllPreparingDrinks_ReturnsOk_WhenOrderItemExists()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var seeder = new TestDataSeeder();

        await seeder.SeedPreparingDrink(db);
      }

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.GetAsync("/api/bar/drinks/preparing");

      response.StatusCode.ShouldBe(HttpStatusCode.OK);

      var drinks = await response.Content.ReadFromJsonAsync<IEnumerable<KitchenOrderDto>>();

      drinks.ShouldNotBeNull();
      drinks.ShouldNotBeEmpty();
    }

    [Fact]
    public async Task MarkDrinksAsReady_ReturnsNotFound_WhenOrderItemDoesntExist()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.PutAsync("/api/bar/order-items/999/ready", null);

      response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task MarkDrinksAsReady_ReturnsOk_WhenOrderItemExists()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var seeder = new TestDataSeeder();

        await seeder.SeedPreparingDrink(db);
      }

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.PutAsync("/api/bar/order-items/7/ready", null);

      response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }
  }
}