using AutoMapper;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Domain.Entities;

namespace RestaurantPosSystem.Application.Mappings
{
  public class InventoryProfile : Profile
  {
    public InventoryProfile()
    {
      CreateMap<InventoryItem, InventoryItemDto>().ForMember(dest => dest.MenuItemName, opt => opt.MapFrom(src => src.MenuItem!.MenuItemName)).ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.MenuItem!.Description)).ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(src => src.MenuItem!.UnitPrice));

      CreateMap<UpdateInventoryItemDto, InventoryItem>();
    }
  }
}