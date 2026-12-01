using YORVIA.YORVIA.Domain.Entities;

namespace YORVIA.YORVIA.Application.Features.Products.InterfacesRepositories
{
    public interface IProductRepository
    {


        Task AddAsync(Product product);
        Task<List<Product>> GetByBrandAsync(Guid brandId);
        Task<List<Product>> GetByIdsAsync(Guid brandId, List<Guid> ids);
        Task<Product?> GetByIdAsync(Guid brandId, Guid productId);
        Task SaveChangesAsync();
    }
}
