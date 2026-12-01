using YORVIA.YORVIA.Domain.Entities;

namespace YORVIA.YORVIA.Application.Features.Orders.InterfacesRepositories
{
    public interface IOrderRepository
    {
        Task AddAsync(Order order);
        Task SaveChangesAsync();
        Task<List<Order>> GetByBrandAsync(Guid brandId, OrderStatus? status);
        Task<Order?> GetByIdAsync(Guid brandId, Guid orderId);
    }
}