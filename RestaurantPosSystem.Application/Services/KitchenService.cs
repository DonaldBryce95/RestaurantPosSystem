using AutoMapper;
using RestaurantPosSystem.Application.Dtos;
using RestaurantPosSystem.Application.Interfaces;
namespace RestaurantPosSystem.Application.Services
{
  public class KitchenService : IKitchenService
  {
    private readonly IKitchenRepository _kitchenRepository;

    private readonly IMapper _mapper;

    public KitchenService(IKitchenRepository kitchenRepository, IMapper mapper)
    {
      _kitchenRepository = kitchenRepository;
      _mapper = mapper;
    }

    public async Task<IEnumerable<KitchenOrderDto>> GetAllPreparingOrderItemsAsync()
    {
      var orderItems = await _kitchenRepository.GetAllPreparingOrderItemsAsync();

      return orderItems.GroupBy(oi => oi.OrderId).Select(group => new KitchenOrderDto
      {
        OrderId = group.Key,
        TableId = group.First().Order!.TableId,
        OrderItems = _mapper.Map<List<OrderItemDto>>(group)
      })
      .ToList();
    }
  }
}