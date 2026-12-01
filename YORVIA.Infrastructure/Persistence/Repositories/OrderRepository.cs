using Microsoft.EntityFrameworkCore;
using YORVIA.Infrastructure.Persistence;
using YORVIA.YORVIA.Application.Features.Orders.InterfacesRepositories;
using YORVIA.YORVIA.Domain.Entities;

namespace YORVIA.YORVIA.Infrastructure.Persistence.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly YORVIADbContext _context;
        public OrderRepository(YORVIADbContext context) => _context = context;

        public async Task AddAsync(Order order) => await _context.orders.AddAsync(order);
        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();


        public async Task<List<Order>> GetByBrandAsync(Guid brandId, OrderStatus? status)
        {
            var query = _context.orders
                .Include(o => o.Items)
                .Where(o => o.BrandId == brandId);

            if (status.HasValue)
                query = query.Where(o => o.Status == status.Value);

            return await query.OrderByDescending(o => o.CreatedAt).ToListAsync();
        }

        public async Task<Order?> GetByIdAsync(Guid brandId, Guid orderId)
            => await _context.orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.BrandId == brandId);
    }
}
