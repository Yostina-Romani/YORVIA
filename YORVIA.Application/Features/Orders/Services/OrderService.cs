using YORVIA.YORVIA.Application.Features.Orders.Dtos;
using YORVIA.YORVIA.Application.Features.Orders.Interfaces;
using YORVIA.YORVIA.Application.Features.Orders.InterfacesRepositories;
using YORVIA.YORVIA.Application.Features.Products.InterfacesRepositories;
using YORVIA.YORVIA.Application.Features.Store.InterfacesRepositories;
using YORVIA.YORVIA.Domain.Entities;

namespace YORVIA.YORVIA.Application.Features.Orders.Services
{
    

    public class OrderService : IOrderService
    {
        private readonly IBrandRepository _brandRepository;
        private readonly IProductRepository _productRepository;
        private readonly IOrderRepository _orderRepository;

        public OrderService(IBrandRepository brandRepository,
                            IProductRepository productRepository,
                            IOrderRepository orderRepository)
        {
            _brandRepository = brandRepository;
            _productRepository = productRepository;
            _orderRepository = orderRepository;
        }

        public async Task<(OrderConfirmationDTO? Result, string? Error)> CreateAsync(
            string slug, CreateOrderRequestDTO model)
        {
            var brand = await _brandRepository.GetBySlugAsync(slug);
            if (brand == null) return (null, "STORE_NOT_FOUND");

            var ids = model.Items.Select(i => i.ProductId).Distinct().ToList();
            var products = await _productRepository.GetByIdsAsync(brand.Id, ids);

            if (products.Count != ids.Count)
                return (null, "One or more products are not available.");

            var order = new Order
            {
                Id = Guid.NewGuid(),
                BrandId = brand.Id,
                CustomerName = model.CustomerName.Trim(),
                CustomerPhone = model.CustomerPhone.Trim(),
                Address = model.Address.Trim(),
                Notes = model.Notes
            };

            foreach (var item in model.Items)
            {
                var product = products.First(p => p.Id == item.ProductId);
                order.Items.Add(new OrderItem
                {
                    Id = Guid.NewGuid(),
                    ProductId = product.Id,
                    ProductName = product.Name,
                    UnitPrice = product.Price,
                    Quantity = item.Quantity
                });
            }

            order.Total = order.Items.Sum(i => i.UnitPrice * i.Quantity);

            await _orderRepository.AddAsync(order);
            await _orderRepository.SaveChangesAsync();

            return (new OrderConfirmationDTO
            {
                OrderId = order.Id,
                Total = order.Total,
                Status = order.Status.ToString()
            }, null);
        }


        public async Task<List<OrderDTO>> GetAllAsync(Guid brandId, OrderStatus? status)
        {
            var orders = await _orderRepository.GetByBrandAsync(brandId, status);
            return orders.Select(MapToDto).ToList();
        }

        public async Task<OrderDTO?> GetByIdAsync(Guid brandId, Guid orderId)
        {
            var order = await _orderRepository.GetByIdAsync(brandId, orderId);
            return order == null ? null : MapToDto(order);
        }

        public async Task<(OrderDTO? Result, string? Error)> UpdateStatusAsync(
            Guid brandId, Guid orderId, OrderStatus newStatus)
        {
            var order = await _orderRepository.GetByIdAsync(brandId, orderId);
            if (order == null) return (null, "NOT_FOUND");

            if (order.Status == OrderStatus.Delivered || order.Status == OrderStatus.Cancelled)
                return (null, "This order is already closed and can't be changed.");

            order.Status = newStatus;
            await _orderRepository.SaveChangesAsync();
            return (MapToDto(order), null);
        }

        private static OrderDTO MapToDto(Order o) => new OrderDTO
        {
            Id = o.Id,
            CustomerName = o.CustomerName,
            CustomerPhone = o.CustomerPhone,
            Address = o.Address,
            Notes = o.Notes,
            Status = o.Status.ToString(),
            Total = o.Total,
            CreatedAt = o.CreatedAt,
            Items = o.Items.Select(i => new OrderItemDTO
            {
                ProductName = i.ProductName,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity
            }).ToList()
        };

    }
}
