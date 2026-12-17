using AutoMapper;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Application.Interfaces;
using RestaurantPosSystem.Domain.Entities;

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

    public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto createCategoryDto)
    {
      if (createCategoryDto == null)
      {
        throw new ArgumentNullException(nameof(createCategoryDto));
      }

      var name = createCategoryDto.CategoryName.Trim();

      var category = await _menuRepository.GetCategoryByCategoryNameAsync(name);

      if(category != null)
      {
        throw new ArgumentException($"Category, {category.CategoryName} already exists.");
      }

      var newCategory = new Category
      {
        CategoryName = name
      };

      var createdCategory = await _menuRepository.CreateCategoryAsync(newCategory);

      return _mapper.Map<CategoryDto>(createdCategory);
    }

    public async Task<MenuItemDto> CreateMenuItemAsync(CreateMenuItemDto createMenuItemDto)
    {
      if(createMenuItemDto == null)
      {
        throw new ArgumentNullException(nameof(createMenuItemDto));
      }

      var category = await _menuRepository.GetCategoryByCategoryIdAsync(createMenuItemDto.CategoryId);

      if(category == null)
      {
        throw new ArgumentException($"Category with ID {createMenuItemDto.CategoryId} does not exist.");
      }

      var inventory = await _menuRepository.GetInventoryAsync()
      ?? new Inventory();

      var item = new MenuItem
      {
        CategoryId = createMenuItemDto.CategoryId,
        MenuItemName = createMenuItemDto.MenuItemName,
        Description = createMenuItemDto.Description,
        UnitPrice = createMenuItemDto.UnitPrice
      };

      item.InventoryItem = new InventoryItem
      {
        Inventory = inventory,
        MenuItem = item,
        StockQuantity = 0
      };

      var menuItem = await _menuRepository.CreateMenuItemAsync(item);

      return _mapper.Map<MenuItemDto>(menuItem);
    }

    public async Task<bool> DeleteCategoryAsync(int categoryId)
    {
      var category = await _menuRepository.GetCategoryByCategoryIdAsync(categoryId);

      if (category == null)
      {
        return false;
      }

      if(category.MenuItems.Any())
      {
        throw new InvalidOperationException("Unable to delete category because it currently contains menu items");
      }

      return await _menuRepository.DeleteCategoryAsync(category);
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
        var reservedQuantity = openOrders.SelectMany(o => o.OrderItems).Where(oi => oi.MenuItemId == menuItemDto.MenuItemId && (oi.OrderItemStatus == OrderItemStatus.Pending || oi.OrderItemStatus == OrderItemStatus.Preparing)).Sum(oi => oi.Quantity);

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

    public async Task<MenuItemDto?> MarkMenuItemAsAvailableAsync(int menuItemId)
    {
      var menuItem = await _menuRepository.GetMenuItemByMenuItemIdAsync(menuItemId);

      if(menuItem == null || menuItem.MenuItemStatus == MenuItemStatus.Available)
      {
        return null;
      }

      menuItem.MenuItemStatus = MenuItemStatus.Available;

      var updatedMenuItem = await _menuRepository.UpdateMenuItemAsync(menuItem);

      return _mapper.Map<MenuItemDto>(updatedMenuItem);
    }

    public async Task<MenuItemDto?> MarkMenuItemAsUnavailableAsync(int menuItemId)
    {
      var menuItem = await _menuRepository.GetMenuItemByMenuItemIdAsync(menuItemId);

      if(menuItem == null || menuItem.MenuItemStatus == MenuItemStatus.Unavailable)
      {
        return null;
      }

      menuItem.MenuItemStatus = MenuItemStatus.Unavailable;

      var updatedMenuItem = await _menuRepository.UpdateMenuItemAsync(menuItem);

      return _mapper.Map<MenuItemDto>(updatedMenuItem);
    }

    public async Task<CategoryDto?> UpdateCategoryAsync(int categoryId, UpdateCategoryDto updateCategoryDto)
    {
      if(updateCategoryDto == null)
      {
        throw new ArgumentNullException(nameof(updateCategoryDto));
      }

      var category = await _menuRepository.GetCategoryByCategoryIdAsync(categoryId);

      if(category == null)
      {
        return null;
      }

      var name = updateCategoryDto.CategoryName.Trim();

      var categoryName = await _menuRepository.GetCategoryByCategoryNameAsync(name);

      if(categoryName != null && category.CategoryId != categoryName.CategoryId)
      {
        throw new ArgumentException($"Category, {categoryName.CategoryName} already exists.");
      }

      category.CategoryName = name;

      var updatedCategory = await _menuRepository.UpdateCategoryAsync(category);

      return _mapper.Map<CategoryDto>(updatedCategory);
    }

    public async Task<MenuItemDto?> UpdateMenuItemAsync(int menuItemId, UpdateMenuItemDto updateMenuItemDto)
    {
      if(updateMenuItemDto == null)
      {
        throw new ArgumentNullException(nameof(updateMenuItemDto));
      }

      var existingMenuItem = await _menuRepository.GetMenuItemByMenuItemIdAsync(menuItemId);

      if(existingMenuItem == null)
      {
        return null;
      }

      var existingCategory = await _menuRepository.GetCategoryByCategoryIdAsync(updateMenuItemDto.CategoryId);

      if(existingCategory == null)
      {
        return null;
      }

      existingMenuItem.CategoryId = updateMenuItemDto.CategoryId;
      existingMenuItem.MenuItemName = updateMenuItemDto.MenuItemName;
      existingMenuItem.Description = updateMenuItemDto.Description;
      existingMenuItem.UnitPrice = updateMenuItemDto.UnitPrice;

      var updatedMenuItem = await _menuRepository.UpdateMenuItemAsync(existingMenuItem);

      return _mapper.Map<MenuItemDto>(updatedMenuItem);
    }

    public async Task<CategoryDto?> GetCategoryByIdAsync(int categoryId)
    {
      var category = await _menuRepository.GetCategoryByCategoryIdAsync(categoryId);

      if(category == null)
      {
        return null;
      }

      return _mapper.Map<CategoryDto>(category);
    }
  }
}