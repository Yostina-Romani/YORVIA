using Microsoft.EntityFrameworkCore;
using YORVIA.Infrastructure.Persistence;
using YORVIA.YORVIA.Application.Features.Products.InterfacesRepositories;
using YORVIA.YORVIA.Domain.Entities;

namespace YORVIA.YORVIA.Infrastructure.Persistence.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly YORVIADbContext _context;
        public ProductRepository(YORVIADbContext context) => _context = context;

        public async Task AddAsync(Product product)
            => await _context.products.AddAsync(product);

        public async Task<List<Product>> GetByBrandAsync(Guid brandId)
            => await _context.products
                .Where(p => p.BrandId == brandId && p.IsActive)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

        public async Task SaveChangesAsync()
            => await _context.SaveChangesAsync();

        public async Task<Product?> GetByIdAsync(Guid brandId, Guid productId)
    => await _context.products
        .FirstOrDefaultAsync(p => p.Id == productId && p.BrandId == brandId && p.IsActive);

        public async Task<List<Product>> GetByIdsAsync(Guid brandId, List<Guid> ids)
    => await _context.products
        .Where(p => p.BrandId == brandId && p.IsActive && ids.Contains(p.Id))
        .ToListAsync();
    }
}
