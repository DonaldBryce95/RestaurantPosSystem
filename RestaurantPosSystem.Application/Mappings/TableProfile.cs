using AutoMapper;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Domain.Entities;

namespace RestaurantPosSystem.Application.Mappings
{
  public class TableProfile : Profile
  {
    public TableProfile()
    {
      CreateMap<Table, TableDto>();
    }
  }
}