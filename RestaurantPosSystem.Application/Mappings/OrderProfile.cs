using AutoMapper;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Domain.Entities;

namespace RestaurantPosSystem.Application.Mappings
{
  public class OrderProfile : Profile
  {
    public OrderProfile()
    {
      CreateMap<OrderItem, OrderItemDto>().ForMember(dest => dest.MenuItemName, opt => opt.MapFrom(src => src.MenuItem != null
      ? src.MenuItem.MenuItemName
      : string.Empty))
      .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.MenuItem != null
      ? src.MenuItem.Description
      : string.Empty));

      CreateMap<Order, OrderDto>();
    }
  }
}