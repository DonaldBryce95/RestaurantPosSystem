using System.Formats.Asn1;
using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Domain.Entities;
using RestaurantPosSystem.Infrastructure.Data;
using RestaurantPosSystem.Tests.Helpers;
using Shouldly;

namespace RestaurantPosSystem.Tests.Integration
{
  public class AdminApiIntegrationTests
  {
    [Fact]
    public async Task CreateMenuItem_ReturnsCreated_WhenDtoIsValid()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var createMenuItemDto = new CreateMenuItemDto
      {
          CategoryId = 6,
          MenuItemName = "Chips",
          Description = "Delicious Chips",
          UnitPrice = 4.99m
      };

      var response = await client.PostAsJsonAsync("/api/admin/menuItems", createMenuItemDto);

      response.StatusCode.ShouldBe(HttpStatusCode.Created);

      var result = await response.Content.ReadFromJsonAsync<MenuItemDto>();

      result.ShouldNotBeNull();
      result.MenuItemName.ShouldBe("Chips");
      result.Description.ShouldBe("Delicious Chips");
      result.UnitPrice.ShouldBe(4.99m);

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var inventoryItem = await db.InventoryItems.FirstOrDefaultAsync(ii => ii.MenuItem!.MenuItemName == "Chips");

        inventoryItem.ShouldNotBeNull();
        inventoryItem.StockQuantity.ShouldBe(0);
      }
    }

    [Fact]
    public async Task UpdateMenuItem_ReturnsNotFound_WhenMenuItemDoesntExist()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var updateMenuItemDto = new UpdateMenuItemDto
      {
        CategoryId = 6,
        MenuItemName = "Chips",
        Description = "Delicious Chips",
        UnitPrice = 4.99m
      };

      var response = await client.PutAsJsonAsync("/api/admin/menuItems/999", updateMenuItemDto);

      response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateMenuItem_ReturnsOk_WhenDtoIsValid()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      MenuItem menuItem;

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        menuItem = new MenuItem
        {
          CategoryId = 6,
          MenuItemName = "Chips",
          Description = "Delicious Chips",
          UnitPrice = 4.99m
        };

        db.MenuItems.Add(menuItem);

        await db.SaveChangesAsync();
      }

      var menuItemId = menuItem.MenuItemId;

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var updateMenuItemDto = new UpdateMenuItemDto
      {
        CategoryId = 6,
        MenuItemName = "Loaded Chips",
        Description = "Freshly cooked chips",
        UnitPrice = 5.99m
      };

      var response = await client.PutAsJsonAsync($"/api/admin/menuItems/{menuItemId}", updateMenuItemDto);

      response.StatusCode.ShouldBe(HttpStatusCode.OK);

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var updatedMenuItem = await db.MenuItems.FirstOrDefaultAsync(mi => mi.MenuItemId == menuItemId);

        updatedMenuItem.ShouldNotBeNull();
        updatedMenuItem.CategoryId.ShouldBe(6);
        updatedMenuItem.MenuItemName.ShouldBe("Loaded Chips");
        updatedMenuItem.Description.ShouldBe("Freshly cooked chips");
        updatedMenuItem.UnitPrice.ShouldBe(5.99m);
      }
    }

    [Fact]
    public async Task UpdateStockQuantity_ReturnsNotFound_WhenInventoryItemDoesntExist()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var updateInventoryItemDto = new UpdateInventoryItemDto
      {
        StockQuantity = 10,
        MenuItemName = "Chips",
        Description = "Delicious Chips",
        UnitPrice = 4.99m
      };

      var response = await client.PutAsJsonAsync("/api/admin/inventoryItems/999", updateInventoryItemDto);

      response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateStockQuantity_ReturnsOk_WhenDtoIsValid()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      InventoryItem inventoryItem;

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var inventory = new Inventory();

        var category = new Category
        {
          CategoryName = "Sides"
        };

        db.Categories.Add(category);
        await db.SaveChangesAsync();

        var menuItem = new MenuItem
        {
            CategoryId = category.CategoryId,
            MenuItemName = "Chips",
            Description = "Delicious Chips",
            UnitPrice = 4.99m
        };

        inventoryItem = new InventoryItem
        {
          Inventory = inventory,
          MenuItem = menuItem,
          StockQuantity = 10
        };

        db.InventoryItems.Add(inventoryItem);

        await db.SaveChangesAsync();
      }

      var inventoryItemId = inventoryItem.InventoryItemId;

      var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var updateStockQuantityDto = new UpdateInventoryItemDto
      {
        StockQuantity = 15,
        MenuItemName = "Chips",
        Description = "Delicious Chips",
        UnitPrice = 4.99m
      };

      var response = await client.PutAsJsonAsync($"/api/admin/inventoryItems/{inventoryItemId}", updateStockQuantityDto);

      response.StatusCode.ShouldBe(HttpStatusCode.OK);

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var updatedInventoryItem = await db.InventoryItems.FirstOrDefaultAsync(ii => ii.InventoryItemId == inventoryItemId);

        updatedInventoryItem.ShouldNotBeNull();
        updatedInventoryItem.StockQuantity.ShouldBe(15);
      }
    }

    [Fact]
    public async Task MarkMenuItemAsUnavailable_ReturnsNotFound_WhenMenuItemDoesntExist()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.PutAsync("/api/admin/menuItems/999/unavailable", null);

      response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task MarkMenuItemAsUnavailable_ReturnsOk_WhenMenuItemExists()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      InventoryItem inventoryItem;

      MenuItem menuItem;

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var inventory = new Inventory();

        var category = new Category
        {
          CategoryName = "Sides"
        };

        db.Categories.Add(category);
        await db.SaveChangesAsync();

        menuItem = new MenuItem
        {
            CategoryId = category.CategoryId,
            MenuItemName = "Chips",
            Description = "Delicious Chips",
            UnitPrice = 4.99m
        };

        inventoryItem = new InventoryItem
        {
          Inventory = inventory,
          MenuItem = menuItem,
          StockQuantity = 10
        };

        db.InventoryItems.Add(inventoryItem);

        await db.SaveChangesAsync();
      }

      var menuItemId = menuItem.MenuItemId;

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.PutAsync($"/api/admin/menuItems/{menuItemId}/unavailable", null);

      response.StatusCode.ShouldBe(HttpStatusCode.OK);

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var updatedMenuItem = await db.MenuItems.FirstOrDefaultAsync(mi => mi.MenuItemId == menuItemId);

        updatedMenuItem.ShouldNotBeNull();
        updatedMenuItem.MenuItemStatus.ShouldBe(MenuItemStatus.Unavailable);
      }
    }

    [Fact]
    public async Task MarkMenuItemAsAvailable_ReturnsOk_WhenMenuItemExists()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      InventoryItem inventoryItem;

      MenuItem menuItem;

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var inventory = new Inventory();

        var category = new Category
        {
          CategoryName = "Sides"
        };

        db.Categories.Add(category);
        await db.SaveChangesAsync();

        menuItem = new MenuItem
        {
          CategoryId = category.CategoryId,
          MenuItemName = "Chips",
          Description = "Delicious Chips",
          UnitPrice = 4.99m,
          MenuItemStatus = MenuItemStatus.Unavailable
        };

        inventoryItem = new InventoryItem
        {
          Inventory = inventory,
          MenuItem = menuItem,
          StockQuantity = 10
        };

        db.InventoryItems.Add(inventoryItem);

        await db.SaveChangesAsync();
      }

      var menuItemId = menuItem.MenuItemId;

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.PutAsync($"/api/admin/menuItems/{menuItemId}/available", null);

      response.StatusCode.ShouldBe(HttpStatusCode.OK);

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var updatedMenuItem = await db.MenuItems.FirstOrDefaultAsync(mi => mi.MenuItemId == menuItemId);

        updatedMenuItem.ShouldNotBeNull();
        updatedMenuItem.MenuItemStatus.ShouldBe(MenuItemStatus.Available);
      }
    }

    [Fact]
    public async Task CreateCategory_ReturnsCreated_WhenDtoIsValid()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var createCategoryDto = new CreateCategoryDto
      {
        CategoryName = "Test Drinks"
      };

      var response = await client.PostAsJsonAsync("/api/admin/categories", createCategoryDto);

      response.StatusCode.ShouldBe(HttpStatusCode.Created);

      var result = await response.Content.ReadFromJsonAsync<CategoryDto>();

      result.ShouldNotBeNull();
      result.CategoryId.ShouldBeGreaterThan(0);
      result.CategoryName.ShouldBe("Test Drinks");
    }

    [Fact]
    public async Task UpdateCategory_ReturnsNotFound_WhenCategoryDoesntExist()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var updateCategoryDto = new UpdateCategoryDto
      {
        CategoryName = "Kids"
      };

      var response = await client.PutAsJsonAsync("/api/admin/categories/999", updateCategoryDto);

      response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateCategory_ReturnsOk()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      int categoryId;

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var category = await db.Categories.FirstOrDefaultAsync(c => c.CategoryName == "Drinks");

        category.ShouldNotBeNull();
        categoryId = category.CategoryId;
      }

      
      var updateCategoryDto = new UpdateCategoryDto
      {
        CategoryName = "Kids Menu"
      };

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.PutAsJsonAsync($"/api/admin/categories/{categoryId}", updateCategoryDto);

      response.StatusCode.ShouldBe(HttpStatusCode.OK);

      var updatedCategory = await response.Content.ReadFromJsonAsync<CategoryDto>();

      updatedCategory.ShouldNotBeNull();
      updatedCategory.CategoryName.ShouldBe("Kids Menu");
    }

    [Fact]
    public async Task UpdateCategory_ReturnsBadRequest_WhenCategoryNameExists()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      int categoryId;

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var category = await db.Categories.FirstOrDefaultAsync(c => c.CategoryName == "Starters");

        category.ShouldNotBeNull();
        categoryId = category.CategoryId;
      }

      var updateCategoryDto = new UpdateCategoryDto
      {
        CategoryName = "Drinks"
      };

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.PutAsJsonAsync($"/api/admin/categories/{categoryId}", updateCategoryDto);

      response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DeleteCategory_ReturnsNotFound_WhenCategoryDoesntExist()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.DeleteAsync("/api/admin/categories/999");

      response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteCategory_ReturnsConflict_WhenCategoryHasMenuItems()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.DeleteAsync("/api/admin/categories/6");

      response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task DeleteCategory_ReturnsNoContent_WhenCategoryIsEmpty()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      int categoryId;

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var category = new Category
        {
          CategoryName = "Kids"
        };

        db.Categories.Add(category);
        await db.SaveChangesAsync();

        categoryId = category.CategoryId;
      }

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.DeleteAsync($"/api/admin/categories/{categoryId}");

      response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task CreateTable_ReturnsCreated_WhenDataIsValid()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var createTableDto = new CreateTableDto
      {
        Capacity = 4
      };

      var response = await client.PostAsJsonAsync("/api/admin/table", createTableDto);

      response.StatusCode.ShouldBe(HttpStatusCode.Created);

      var table = await response.Content.ReadFromJsonAsync<TableDto>();

      response.Headers.Location.ShouldNotBeNull();

      table.ShouldNotBeNull();
      table.Capacity.ShouldBe(4);
      table.TableStatus.ShouldBe(TableStatus.Available);
      table.TableId.ShouldBeGreaterThan(0);
    }

    [Fact]
    public async Task UpdateTable_ReturnsNotFound_WhenTableDoesntExist()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var updateTableDto = new UpdateTableDto
      {
        Capacity = 4
      };

      var response = await client.PutAsJsonAsync("/api/admin/table/999", updateTableDto);

      response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateTable_ReturnsOk_WhenDataIsValid()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      var updateTableDto = new UpdateTableDto
      {
        Capacity = 5
      };

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.PutAsJsonAsync("/api/admin/table/1", updateTableDto);

      response.StatusCode.ShouldBe(HttpStatusCode.OK);

      var table = await response.Content.ReadFromJsonAsync<TableDto>();

      table.ShouldNotBeNull();
      table.TableId.ShouldBe(1);
      table.Capacity.ShouldBe(5);
      table.TableStatus.ShouldBe(TableStatus.Available);
    }

    [Fact]
    public async Task DeleteTable_ReturnsNotFound_WhenTableDoesntExist()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.DeleteAsync("/api/admin/table/999");

      response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsNoContent_WhenDataIsValid()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.DeleteAsync("/api/admin/table/1");

      response.StatusCode.ShouldBe(HttpStatusCode.NoContent);

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var tableExists = await db.Tables.AnyAsync(t => t.TableId == 1);

        tableExists.ShouldBeFalse();
      }
    }

    [Fact]
    public async Task GetInventoryItems_ReturnsOk_WhenInventoryItemsExist()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.GetAsync("/api/admin/inventoryItems");

      response.StatusCode.ShouldBe(HttpStatusCode.OK);

      var result = await response.Content.ReadFromJsonAsync<List<InventoryItemDto>>();

      result.ShouldNotBeNull();
      result.ShouldNotBeEmpty();
    }

    [Fact]
    public async Task GetInventoryItemById_ReturnsOk_WhenInventoryItemExists()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.GetAsync("/api/admin/inventoryItems/10");

      response.StatusCode.ShouldBe(HttpStatusCode.OK);

      var result = await response.Content.ReadFromJsonAsync<InventoryItemDto>();

      result.ShouldNotBeNull();
      result.InventoryItemId.ShouldBe(10);
    }

    [Fact]
    public async Task GetInventoryItemById_ReturnsNotFound_WhenInventoryItemDoesntExist()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.GetAsync("/api/admin/inventoryItems/999");

      response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task MarkMenuItemAsAvailable_ReturnsNotFound_WhenMenuItemDoesNotExist()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.PutAsync("/api/admin/menuItems/999/available", null);

      response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
  }
}