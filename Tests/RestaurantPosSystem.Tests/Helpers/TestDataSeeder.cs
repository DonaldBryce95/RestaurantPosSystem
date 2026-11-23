using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Domain.Entities;
using RestaurantPosSystem.Infrastructure.Data;

namespace RestaurantPosSystem.Tests.Helpers
{
  public class TestDataSeeder
  {
    public async Task SeedOrders(ApplicationDbContext db)
    {
      var order1 = new Order
      {
        OrderId = 1,
        TableId = 1,
        OrderStatus = OrderStatus.Open
      };

      var order2 = new Order
      {
        OrderId = 2,
        TableId = 2,
        OrderStatus = OrderStatus.Open
      };

      var order3 = new Order
      {
        OrderId = 3,
        TableId = 3,
        OrderStatus = OrderStatus.Completed
      };

      var orderItem1 = new OrderItem
      {
        OrderItemId = 1,
        OrderId = 1,
        MenuItemId = 1,
        Quantity = 1,
        UnitPrice = 11.99m,
        OrderItemStatus = OrderItemStatus.Pending
      };

       var orderItem2 = new OrderItem
      {
        OrderItemId = 2,
        OrderId = 1,
        MenuItemId = 2,
        Quantity = 1,
        UnitPrice = 9.99m,
        OrderItemStatus = OrderItemStatus.Pending
      };

      var orderItem3 = new OrderItem
      {
        OrderItemId = 3,
        OrderId = 2,
        MenuItemId = 2,
        Quantity = 1,
        UnitPrice = 9.99m,
        OrderItemStatus = OrderItemStatus.Preparing
      };

      var orderItem4 = new OrderItem
      {
        OrderItemId = 4,
        OrderId = 3,
        MenuItemId = 1,
        Quantity = 1,
        UnitPrice = 11.99m
      };

      var orderItem5 = new OrderItem
      {
        OrderItemId = 5,
        OrderId = 3,
        MenuItemId = 2,
        Quantity = 1,
        UnitPrice = 9.99m
      };

      var orderItem6 = new OrderItem
      {
        OrderItemId = 6,
        OrderId = 3,
        MenuItemId = 3,
        Quantity = 1,
        UnitPrice = 9.99m
      };

      db.Orders.AddRange(order1, order2, order3);

      db.OrderItems.AddRange(
        orderItem1, orderItem2, orderItem3, 
        orderItem4, orderItem5, orderItem6
      );

      await db.SaveChangesAsync();
    }

    public async Task<int> SeedCategoryWithoutMenuItems(ApplicationDbContext db)
    {
      var category = new Category
      {
        CategoryName = "Test Category"
      };

      db.Categories.Add(category);

      await db.SaveChangesAsync();

      return category.CategoryId;
    }

    public async Task SeedPreparingDrink(ApplicationDbContext db)
    {
      var order = new Order
      {
        OrderId = 4,
        TableId = 4,
        OrderStatus = OrderStatus.Open
      };

      var orderItem = new OrderItem
      {
        OrderItemId = 7,
        OrderId = 4,
        MenuItemId = 16,
        Quantity = 1,
        UnitPrice = 1.99m,
        OrderItemStatus = OrderItemStatus.Preparing
      };

      db.Orders.Add(order);
      db.OrderItems.Add(orderItem);

      await db.SaveChangesAsync();
    }
  }
}