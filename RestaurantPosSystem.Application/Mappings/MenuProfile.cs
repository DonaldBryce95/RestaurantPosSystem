using AutoMapper;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Domain.Entities;

namespace RestaurantPosSystem.Application.Mappings
{
  public class MenuProfile : Profile
  {
    public MenuProfile()
    {
      CreateMap<MenuItem, MenuItemDto>().ForMember(dest => dest.StockQuantity, opt => opt.MapFrom(src => src.InventoryItem != null
      ? src.InventoryItem.StockQuantity
      : 0));

      CreateMap<Category, CategoryDto>();
    }
  }
}