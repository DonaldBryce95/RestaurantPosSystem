using AutoMapper;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Application.Interfaces;

namespace RestaurantPosSystem.Application.Services
{
  public class MenuService : IMenuService
  {
    private readonly IMenuRepository _menuRepository;

    private readonly IOrderRepository _orderRepository;

    private readonly IMapper _mapper;

    public MenuService(IMenuRepository menuRepository, IOrderRepository orderRepository, IMapper mapper)
    {
      _menuRepository = menuRepository;
      _orderRepository = orderRepository;
      _mapper = mapper;
    }

    public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
    {
      var categories = await _menuRepository.GetAllCategoriesAsync();

      return _mapper.Map<IEnumerable<CategoryDto>>(categories);
    }

    public async Task<IEnumerable<MenuItemDto>?> GetMenuItemsByCategoryIdAsync(int categoryId)
    {

      var category = await _menuRepository.GetCategoryByCategoryIdAsync(categoryId);

      if(category == null)
      {
        return null;
      }

      var menuItems = await _menuRepository.GetMenuItemsByCategoryIdAsync(categoryId);

      var openOrders = await _orderRepository.GetAllOpenOrdersAsync();

      var menuItemDtos = _mapper.Map<IEnumerable<MenuItemDto>>(menuItems);

      foreach (var menuItemDto in menuItemDtos)
      {
        var reservedQuantity = openOrders.SelectMany(o => o.OrderItems).Where(oi => oi.MenuItemId == menuItemDto.MenuItemId).Sum(oi => oi.Quantity);

        var menuItem = menuItems.First(mi => mi.MenuItemId == menuItemDto.MenuItemId);

        if (menuItem.InventoryItem == null)
        {
          throw new InvalidOperationException($"Inventory record not found for menu item {menuItem.MenuItemId}.");
        }

        var availableStock = menuItem.InventoryItem.StockQuantity - reservedQuantity;

        menuItemDto.AvailableStock = availableStock;
      }

      return menuItemDtos;
    }
  }
}