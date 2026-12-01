using YORVIA.YORVIA.Application.Features.Products.DTOs;
using YORVIA.YORVIA.Application.Features.Products.Interfaces;
using YORVIA.YORVIA.Application.Features.Products.InterfacesRepositories;
using YORVIA.YORVIA.Domain.Entities;

namespace YORVIA.YORVIA.Application.Features.Products.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        public ProductService(IProductRepository repository) => _repository = repository;

        public async Task<ProductDTO> CreateAsync(Guid brandId, CreateProductRequestDTO model)
        {
            var product = new Product
            {
                Id = Guid.NewGuid(),
                BrandId = brandId,
                Name = model.Name.Trim(),
                Description = model.Description,
                Price = model.Price,
                ImageUrl = model.ImageUrl
            };

            await _repository.AddAsync(product);
            await _repository.SaveChangesAsync();

            return MapToDto(product);
        }

        public async Task<List<ProductDTO>> GetAllAsync(Guid brandId)
        {
            var products = await _repository.GetByBrandAsync(brandId);
            return products.Select(MapToDto).ToList();
        }

        private static ProductDTO MapToDto(Product p) => new ProductDTO
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            ImageUrl = p.ImageUrl
        };

        public async Task<ProductDTO?> UpdateAsync(Guid brandId, Guid productId, UpdateProductRequestDTO model)
        {
            var product = await _repository.GetByIdAsync(brandId, productId);
            if (product == null) return null;

            product.Name = model.Name.Trim();
            product.Description = model.Description;
            product.Price = model.Price;
            product.ImageUrl = model.ImageUrl;

            await _repository.SaveChangesAsync();
            return MapToDto(product);
        }

        public async Task<bool> DeleteAsync(Guid brandId, Guid productId)
        {
            var product = await _repository.GetByIdAsync(brandId, productId);
            if (product == null) return false;

            product.IsActive = false;   // حذف ناعم، المنتج بيختفي من الموقع بس بيفضل في القاعدة
            await _repository.SaveChangesAsync();
            return true;
        }

    }
}
