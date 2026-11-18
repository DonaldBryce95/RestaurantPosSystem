using AutoMapper;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Domain.Entities;

namespace RestaurantPosSystem.Application.Mappings
{
  public class InventoryProfile : Profile
  {
    public InventoryProfile()
    {
      CreateMap<InventoryItem, InventoryItemDto>();

      CreateMap<UpdateStockQuantityDto, InventoryItem>();
    }
  }
}