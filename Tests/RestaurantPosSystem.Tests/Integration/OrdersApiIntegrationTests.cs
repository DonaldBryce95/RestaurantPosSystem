using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using RestaurantPosSystem.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Infrastructure.Data;
using RestaurantPosSystem.Tests.Helpers;
using Shouldly;

namespace RestaurantPosSystem.Tests.Integration
{
  public class OrdersApiIntegrationTests
  {
    [Fact]
    public async Task AddOrderItemToOrder_ReturnsNotFound_WhenOrderDoesNotExist()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.PostAsync("/api/orders/999/items/1", null);

      response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task AddOrderItemToOrder_ReturnsOk_WhenOrderExists()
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

      var response = await client.PostAsync("/api/orders/1/items/3", null);

      response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetOrderById_ReturnsNotFound_WhenOrderDoesntExist()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.GetAsync("/api/orders/999");

      response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetOrderById_ReturnsOk_WhenOrderExists()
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

      var response = await client.GetAsync("/api/orders/1");

      response.StatusCode.ShouldBe(HttpStatusCode.OK);

      var order = await response.Content.ReadFromJsonAsync<OrderDto>();

      order.ShouldNotBeNull();
      order.OrderId.ShouldBe(1);
      order.OrderItems.Count.ShouldBe(2);
    }

    [Fact]
    public async Task GetOrderByTableId_ReturnsNotFound_WhenTableDoesntExist()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.GetAsync("/api/orders/table/999");

      response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetOrderByTableId_ReturnsOk_WhenTableExists()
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

      var response = await client.GetAsync("/api/orders/table/1");

      response.StatusCode.ShouldBe(HttpStatusCode.OK);

      var order = await response.Content.ReadFromJsonAsync<OrderDto>();

      order.ShouldNotBeNull();
      order.TableId.ShouldBe(1);
    }

    [Fact]
    public async Task GetOrderByTableId_ReturnsNotFound_WhenOrderIsNotOpen()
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

      var response = await client.GetAsync("/api/orders/table/3");

      response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task SendOrderItemsToKitchen_ReturnsNotFound_WhenOrderDoesNotExist()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.PostAsync("/api/orders/999/send-to-kitchen", null);

      response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task SendOrderItemsToKitchen_ReturnsOk_WhenOrderExists()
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

      var response = await client.PostAsync("/api/orders/1/send-to-kitchen", null);

      response.StatusCode.ShouldBe(HttpStatusCode.OK);

      var order = await response.Content.ReadFromJsonAsync<OrderDto>();

      order.ShouldNotBeNull();
      order!.OrderId.ShouldBe(1);
      order.OrderItems.Count.ShouldBe(2);
    }

    [Fact]
    public async Task MarkOrderItemAsServed_ReturnsNotFound_WhenOrderItemDoesntExist()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.PutAsync("/api/orders/order-items/999/served", null);

      response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task MarkOrderItemAsServed_ReturnsOk_WhenOrderItemExists()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var seeder = new TestDataSeeder();

        await seeder.SeedOrders(db);

        var dbOrderItem = await db.OrderItems
        .FirstAsync(oi => oi.OrderItemId == 3);

        dbOrderItem.OrderItemStatus = OrderItemStatus.Ready;

        await db.SaveChangesAsync();
      }

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.PutAsync("/api/orders/order-items/3/served", null);

      response.StatusCode.ShouldBe(HttpStatusCode.OK);

      var orderItem = await response.Content.ReadFromJsonAsync<OrderItemDto>();

      orderItem.ShouldNotBeNull();
      orderItem.OrderItemId.ShouldBe(3);
      orderItem.OrderItemStatus.ShouldBe(OrderItemStatus.Served);
    }

    [Fact]
    public async Task CompleteOrder_ReturnsNotFound_WhenOrderDoesNotExist()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.PostAsync("/api/orders/999/complete", null);

      response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CompleteOrder_ReturnsOk_WhenOrderExists()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var seeder = new TestDataSeeder();

        await seeder.SeedOrders(db);

        var orderItems = await db.OrderItems
        .Where(oi => oi.OrderId == 1)
        .ToListAsync();

        foreach (var item in orderItems)
        {
          item.OrderItemStatus = OrderItemStatus.Served;
        }

        await db.SaveChangesAsync();
      }

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var response = await client.PostAsync("/api/orders/1/complete", null);

      response.StatusCode.ShouldBe(HttpStatusCode.OK);

      var payment = await response.Content.ReadFromJsonAsync<PaymentDto>();

      payment.ShouldNotBeNull();
      payment.OrderId.ShouldBe(1);
      payment.Total.ShouldBe(21.98m);
    }
  }
}