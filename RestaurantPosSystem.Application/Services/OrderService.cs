using AutoMapper;
using Microsoft.AspNetCore.SignalR;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Application.Events;
using RestaurantPosSystem.Application.Hubs;
using RestaurantPosSystem.Application.Interfaces;
using RestaurantPosSystem.Domain.Entities;

namespace RestaurantPosSystem.Application.Services
{
  public class OrderService : IOrderService
  {
    private readonly IOrderRepository _orderRepository;

    private readonly IMenuRepository _menuRepository;

    private readonly IEventPublisher _eventPublisher;

    private readonly IHubContext<RestaurantHub> _hubContext;

    private readonly IMapper _mapper;

    public OrderService(IOrderRepository orderRepository, IMenuRepository menuRepository, IEventPublisher eventPublisher, IMapper mapper, IHubContext<RestaurantHub> hubContext)
    {
      _orderRepository = orderRepository;
      _menuRepository = menuRepository;
      _eventPublisher = eventPublisher;
      _mapper = mapper;
      _hubContext = hubContext;
    }

    public async Task<OrderDto?> AddOrderItemToOrderAsync(int orderId, int menuItemId)
    {
      var order = await _orderRepository.GetOrderByOrderIdAsync(orderId);

      if(order == null)
      {
        return null;
      }

      if (order.OrderStatus != OrderStatus.Open)
      {
        throw new InvalidOperationException("Cannot add items to an order that is not open.");
      }

      var item = await _menuRepository.GetMenuItemByMenuItemIdAsync(menuItemId);

      if(item == null)
      {
        return null;
      }

      if (item.MenuItemStatus == MenuItemStatus.Unavailable)
      {
        throw new InvalidOperationException("Menu item is unavailable.");
      }

      var openOrders = await _orderRepository.GetAllOpenOrdersAsync();

      var reservedQuantity = openOrders.SelectMany(o => o.OrderItems).Where(oi => oi.MenuItemId == menuItemId && (oi.OrderItemStatus == OrderItemStatus.Pending || oi.OrderItemStatus == OrderItemStatus.Preparing)).Sum(oi => oi.Quantity);

      if (item.InventoryItem == null)
      {
        throw new InvalidOperationException("Inventory record not found.");
      }
  
      if (reservedQuantity + 1 > item.InventoryItem.StockQuantity)
      {
        throw new InvalidOperationException("Insufficient available stock.");
      }

      var orderItemMatch = order.OrderItems.FirstOrDefault(oi => oi.MenuItemId == menuItemId && oi.OrderItemStatus == OrderItemStatus.Pending);

      if(orderItemMatch == null)
      {
        var orderItem = new OrderItem
        {
          OrderId = order.OrderId,
          MenuItemId = item.MenuItemId,
          Quantity = 1,
          UnitPrice = item.UnitPrice,
        };

        order.OrderItems.Add(orderItem);
      }
      else
      {
        orderItemMatch.Quantity++;
      }

      await _orderRepository.SaveChangesAsync();

      return _mapper.Map<OrderDto>(order);
    }

    public async Task<PaymentDto?> CompleteOrderAsync(int orderId)
    {
      var order = await _orderRepository.GetOrderByOrderIdAsync(orderId);

      if(order == null)
      {
        return null;
      }

      if (order.OrderStatus != OrderStatus.Open)
      {
        throw new InvalidOperationException("Only open orders can be completed.");
      }

      if (!order.OrderItems.Any())
      {
        throw new InvalidOperationException("Cannot complete an empty order.");
      }

      if(order.OrderItems.Any(oi => oi.OrderItemStatus != OrderItemStatus.Served))
      {
        throw new InvalidOperationException("All order items must be served before payment.");
      }

      decimal total = order.OrderItems.Sum(item => item.UnitPrice * item.Quantity);

      if (order.Table == null)
      {
        throw new InvalidOperationException($"Table not found for order {order.OrderId}.");
      }

      order.OrderStatus = OrderStatus.Completed;
      order.Table.TableStatus = TableStatus.Available;

      await _orderRepository.SaveChangesAsync();

      return new PaymentDto
      {
        OrderId = order.OrderId,
        Total = total
      };
    }

    public async Task<OrderDto?> GetOrderByOrderIdAsync(int orderId)
    {
      var order = await _orderRepository.GetOrderByOrderIdAsync(orderId);

      if(order == null)
      {
        return null;
      }

      return _mapper.Map<OrderDto>(order);
    }

    public async Task<OrderDto?> GetOrderByTableIdAsync(int tableId)
    {
      if(tableId <= 0)
      {
        throw new InvalidOperationException("TableId: Must be greater than 0.");
      }

      var order = await _orderRepository.GetOrderByTableIdAsync(tableId);

      if (order == null)
      {
        return null;
      }

      return _mapper.Map<OrderDto>(order);
    }

    public async Task<OrderItemDto?> MarkOrderItemAsServedAsync(int orderItemId)
    {
      var orderItem = await _orderRepository.GetOrderItemByIdAsync(orderItemId);

      if(orderItem == null)
      {
        return null;
      }

      if(orderItem.OrderItemStatus != OrderItemStatus.Ready)
      {
        throw new InvalidOperationException("Only ready order items can be marked as served.");
      }

      orderItem.OrderItemStatus = OrderItemStatus.Served;

      await _orderRepository.SaveChangesAsync();

      return _mapper.Map<OrderItemDto>(orderItem);
    }

    public async Task<OrderDto?> SendOrderItemsToKitchenAsync(int orderId)
    {
      var order = await _orderRepository.GetOrderByOrderIdAsync(orderId);

      if(order == null)
      {
        return null;
      }

      if (order.OrderStatus != OrderStatus.Open)
      {
        throw new InvalidOperationException("Cannot send items from an order that is not open.");
      }

      var pendingItems = order.OrderItems.Where(oi => oi.OrderItemStatus == OrderItemStatus.Pending).ToList();

      var kitchenItems = pendingItems.Where(oi => oi.MenuItem!.CategoryId != 10).ToList();

      var drinkItems = pendingItems.Where(oi => oi.MenuItem!.CategoryId == 10).ToList();

      if(!pendingItems.Any())
      {
        throw new InvalidOperationException("No pending items to send for preparation.");
      }

      var orderSentToBar = new OrderSentToBarEvent
      {
        OrderId = order.OrderId,
        TableId = order.TableId,

        Items = drinkItems.Select(item => new KitchenOrderItemEvent
        {
          MenuItemId = item.MenuItemId,
          MenuItemName = item.MenuItem!.MenuItemName,
          Quantity = item.Quantity,
          UnitPrice = item.UnitPrice
        }).ToList()
      };

      var orderSentEvent = new OrderSentToKitchenEvent
      {
        OrderId = order.OrderId,
        TableId = order.TableId,

        Items = kitchenItems.Select(item => new KitchenOrderItemEvent
        {
          MenuItemId = item.MenuItemId,
          MenuItemName = item.MenuItem!.MenuItemName,
          Quantity = item.Quantity,
          UnitPrice = item.UnitPrice
        }).ToList()
      };

      foreach(var item in pendingItems)
      {
        item.OrderItemStatus = OrderItemStatus.Preparing;
      }

      await _orderRepository.SaveChangesAsync();

      if(kitchenItems.Any())
      {
        await _eventPublisher.PublishAsync(orderSentEvent);
        await _hubContext.Clients.Group("Kitchen").SendAsync("FoodUpdated");
      }

      if (drinkItems.Any())
      {
        await _eventPublisher.PublishAsync(orderSentToBar);
        await _hubContext.Clients.Group("Bar").SendAsync("DrinksUpdated");
      }

      return _mapper.Map<OrderDto>(order);
    }

    public async Task<OrderItemDto?> MarkOrderItemAsReadyAsync(int orderItemId)
    {
      var orderItem = await _orderRepository.GetOrderItemByIdAsync(orderItemId);

      if(orderItem == null)
      {
        return null;
      }

      if (orderItem.OrderItemStatus != OrderItemStatus.Preparing)
      {
        throw new InvalidOperationException(
        "Only items currently being prepared can be marked as ready.");
      }

      if(orderItem.MenuItem?.InventoryItem == null)
      {
        throw new InvalidOperationException("Inventory record not found.");
      }

      if(orderItem.MenuItem.InventoryItem.StockQuantity < orderItem.Quantity)
      {
        throw new InvalidOperationException("Insufficient stock.");
      }

      orderItem.MenuItem.InventoryItem.StockQuantity -= orderItem.Quantity;

      orderItem.OrderItemStatus = OrderItemStatus.Ready;

      await _orderRepository.SaveChangesAsync();

      return _mapper.Map<OrderItemDto>(orderItem);
    }

    public async Task<bool> PublishOrderItemReadyAsync(int orderItemId)
    {
      var orderItem = await _orderRepository.GetOrderItemByIdAsync(orderItemId);

      if(orderItem == null)
      {
        return false;
      }

      if(orderItem.OrderItemStatus != OrderItemStatus.Preparing)
      {
        throw new InvalidOperationException("Only items currently being prepared can be marked as ready.");
      }

      var orderReadyEvent = new OrderItemReadyEvent
      {
        OrderItemId = orderItemId
      };

      await _eventPublisher.PublishAsync(orderReadyEvent);

      return true;
    }
  }
}