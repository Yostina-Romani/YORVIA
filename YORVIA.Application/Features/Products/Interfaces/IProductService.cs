using YORVIA.YORVIA.Application.Features.Products.DTOs;

namespace YORVIA.YORVIA.Application.Features.Products.Interfaces
{
    public interface IProductService
    {
        Task<ProductDTO> CreateAsync(Guid brandId, CreateProductRequestDTO model);
        Task<List<ProductDTO>> GetAllAsync(Guid brandId);

        Task<ProductDTO?> UpdateAsync(Guid brandId, Guid productId, UpdateProductRequestDTO model);
        Task<bool> DeleteAsync(Guid brandId, Guid productId);
    }
}
