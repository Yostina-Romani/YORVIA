using YORVIA.YORVIA.Application.Features.Orders.Dtos;
using YORVIA.YORVIA.Domain.Entities;

namespace YORVIA.YORVIA.Application.Features.Orders.Interfaces
{
    public interface IOrderService
    {
        Task<(OrderConfirmationDTO? Result, string? Error)> CreateAsync(string slug, CreateOrderRequestDTO model);

        Task<List<OrderDTO>> GetAllAsync(Guid brandId, OrderStatus? status);
        Task<OrderDTO?> GetByIdAsync(Guid brandId, Guid orderId);
        Task<(OrderDTO? Result, string? Error)> UpdateStatusAsync(Guid brandId, Guid orderId, OrderStatus newStatus);
    }
}
