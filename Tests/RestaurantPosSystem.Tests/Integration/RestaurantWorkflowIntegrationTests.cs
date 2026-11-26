using System.Net;
using System.Net.Http.Json;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Domain.Entities;
using Shouldly;
using RestaurantPosSystem.Application.Events;
using MassTransit.Testing;
using RestaurantPosSystem.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using RestaurantPosSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace RestaurantPosSystem.Tests.Integration
{
  public class RestaurantWorkflowIntegrationTests
  {
    [Fact]
    public async Task CompleteRestaurantWorkflow_Succeeds()
    {
      using var factory = new CustomWebApplicationFactory();

      factory.InitializeDatabase();

      using var client = factory.CreateClient();
      await AuthenticationHelper.AuthenticateAsAdminAsync(client);

      var harness = factory.Services.GetTestHarness();

      var response = await client.PostAsJsonAsync(
        "/api/tables",
        new AssignTableDto { TableId = 2 }
      );

      response.StatusCode.ShouldBe(HttpStatusCode.OK);

      var order = await response.Content.ReadFromJsonAsync<OrderDto>();

      order.ShouldNotBeNull();
      order.TableId.ShouldBe(2);
      order.OrderItems.ShouldBeEmpty();

      var addItemResponse = await client.PostAsync(
        $"/api/orders/{order.OrderId}/items/1",
        null
      );

      addItemResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

      var addDrinkResponse = await client.PostAsync(
        $"/api/orders/{order.OrderId}/items/16",
        null
      );

      addDrinkResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

      var getOrderResponse = await client.GetAsync(
        $"/api/orders/{order.OrderId}"
      );

      getOrderResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

      var updatedOrder = await getOrderResponse.Content.ReadFromJsonAsync<OrderDto>();

      updatedOrder.ShouldNotBeNull();
      updatedOrder.OrderItems.Count.ShouldBe(2);

      var sendOrderResponse = await client.PostAsync(
        $"/api/orders/{order.OrderId}/send-to-kitchen",
        null
      );

      sendOrderResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

      var preparingOrderResponse = await client.GetAsync(
        $"/api/orders/{order.OrderId}"
      );

      preparingOrderResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

      var preparingOrder = await preparingOrderResponse.Content.ReadFromJsonAsync<OrderDto>();

      preparingOrder.ShouldNotBeNull();

      preparingOrder.OrderItems.Count.ShouldBe(2);

      preparingOrder.OrderItems.ShouldAllBe(item => item.OrderItemStatus == OrderItemStatus.Preparing);

      var item = preparingOrder.OrderItems.First(i => i.MenuItemId == 1);

      var foodOrderItemId = item.OrderItemId;

      var kitchenResponse = await client.PutAsync(
        $"/api/kitchen/order-items/{foodOrderItemId}/ready",
        null
      );

      kitchenResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

      var eventConsumed = await harness.Consumed.Any<OrderItemReadyEvent>(
        x => x.Context.Message.OrderItemId == foodOrderItemId
      );

      eventConsumed.ShouldBeTrue();

      var readyOrderResponse = await client.GetAsync(
        $"/api/orders/{order.OrderId}"
      );

      readyOrderResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

      var readyOrder = await readyOrderResponse.Content.ReadFromJsonAsync<OrderDto>();

      readyOrder.ShouldNotBeNull();

      var preparingDrink = readyOrder.OrderItems.First(i => i.MenuItemId == 16);

      var drinkOrderItemId = preparingDrink.OrderItemId;

      var readyDrinkResponse = await client.PutAsync(
        $"/api/bar/order-items/{drinkOrderItemId}/ready", null
      );

      readyDrinkResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

      var drinkEventConsumed = await harness.Consumed.Any<OrderItemReadyEvent>(
        x => x.Context.Message.OrderItemId == drinkOrderItemId
      );

      drinkEventConsumed.ShouldBeTrue();

      var updatedReadyOrderResponse = await client.GetAsync(
        $"/api/orders/{order.OrderId}"
      );

      updatedReadyOrderResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

      var updatedReadyOrder = await updatedReadyOrderResponse.Content.ReadFromJsonAsync<OrderDto>();

      updatedReadyOrder.ShouldNotBeNull();

      updatedReadyOrder.OrderItems
        .First(i => i.MenuItemId == 1)
        .OrderItemStatus.ShouldBe(OrderItemStatus.Ready);

      updatedReadyOrder.OrderItems
        .First(i => i.MenuItemId == 16)
        .OrderItemStatus.ShouldBe(OrderItemStatus.Ready);

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var soupInventory = await db.InventoryItems.SingleAsync(ii => ii.MenuItemId == 1);

        var waterInventory = await db.InventoryItems.SingleAsync(ii => ii.MenuItemId == 16);

        soupInventory.StockQuantity.ShouldBe(34);
        waterInventory.StockQuantity.ShouldBe(28);
      }

      var foodServedResponse = await client.PutAsync(
        $"/api/orders/order-items/{foodOrderItemId}/served", null
      );

      foodServedResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

      var drinkServedResponse = await client.PutAsync(
        $"/api/orders/order-items/{drinkOrderItemId}/served", null
      );

      drinkServedResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

      var servedOrderResponse = await client.GetAsync(
        $"/api/orders/{order.OrderId}"
      );

      servedOrderResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

      var servedOrder = await servedOrderResponse.Content.ReadFromJsonAsync<OrderDto>();

      servedOrder.ShouldNotBeNull();

      servedOrder.OrderItems.Count.ShouldBe(2);

      servedOrder.OrderItems.ShouldAllBe(
        item => item.OrderItemStatus == OrderItemStatus.Served
      );

      var completedOrderResponse = await client.PostAsync(
        $"/api/orders/{order.OrderId}/complete", null
      );

      completedOrderResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

      var completedOrderGetResponse = await client.GetAsync(
        $"/api/orders/{order.OrderId}"
      );

      completedOrderGetResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

      var completedOrder = await completedOrderGetResponse.Content.ReadFromJsonAsync<OrderDto>();

      completedOrder.ShouldNotBeNull();

      completedOrder.OrderStatus.ShouldBe(OrderStatus.Completed);

      var tableResponse = await client.GetAsync("/api/tables/2");

      tableResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

      var table = await tableResponse.Content.ReadFromJsonAsync<TableDto>();

      table.ShouldNotBeNull();
      table.TableStatus.ShouldBe(TableStatus.Available);
    }
  }
}