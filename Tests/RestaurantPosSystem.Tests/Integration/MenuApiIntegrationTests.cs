using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Infrastructure.Data;
using RestaurantPosSystem.Tests.Helpers;
using Shouldly;

namespace RestaurantPosSystem.Tests.Integration
{
  public class MenuApiIntegrationTests
  {
    [Fact]
    public async Task GetAllCategories_ReturnsOk_WhenCategoriesExist()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.GetAsync("/api/menu/categories");

      response.StatusCode.ShouldBe(HttpStatusCode.OK);

      var categories = await response.Content.ReadFromJsonAsync<IEnumerable<CategoryDto>>();

      categories.ShouldNotBeNull();
      categories.Count().ShouldBe(5);
    }

    [Fact]
    public async Task GetMenuItemsByCategoryId_ReturnsNotFound_WhenCategoryDoesNotExist()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.GetAsync("/api/menu/categories/999/items");

      response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetMenuItemsByCategoryId_ReturnsOk_WhenCategoryHasNoMenuItems()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      int categoryId;

      using (var scope = factory.Services.CreateScope())
      {
         var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var seeder = new TestDataSeeder();

        categoryId = await seeder.SeedCategoryWithoutMenuItems(db);
      }

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.GetAsync($"/api/menu/categories/{categoryId}/items");

      response.StatusCode.ShouldBe(HttpStatusCode.OK);

      var items = await response.Content.ReadFromJsonAsync<IEnumerable<MenuItemDto>>();

      items.ShouldNotBeNull();
      items.ShouldBeEmpty();
    }

    [Fact]
    public async Task GetMenuItemsByCategoryId_ReturnsOk_WhenCategoryHasMenuItems()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.GetAsync("/api/menu/categories/6/items");

      response.StatusCode.ShouldBe(HttpStatusCode.OK);

      var items = await response.Content.ReadFromJsonAsync<IEnumerable<MenuItemDto>>();

      items.ShouldNotBeNull();
      items.ShouldNotBeEmpty();
    }
  }
}