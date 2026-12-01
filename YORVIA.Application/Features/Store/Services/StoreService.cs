using YORVIA.YORVIA.Application.Features.Products.DTOs;
using YORVIA.YORVIA.Application.Features.Products.InterfacesRepositories;
using YORVIA.YORVIA.Application.Features.Store.Dtos;
using YORVIA.YORVIA.Application.Features.Store.Interfaces;
using YORVIA.YORVIA.Application.Features.Store.InterfacesRepositories;

namespace YORVIA.YORVIA.Application.Features.Store.Services
{
    
    public class StoreService : IStoreService
    {
        private readonly IBrandRepository _brandRepository;
        private readonly IProductRepository _productRepository;

        public StoreService(IBrandRepository brandRepository, IProductRepository productRepository)
        {
            _brandRepository = brandRepository;
            _productRepository = productRepository;
        }

        public async Task<StoreDTO?> GetBySlugAsync(string slug)
        {
            var brand = await _brandRepository.GetBySlugAsync(slug);
            if (brand == null) return null;

            var products = await _productRepository.GetByBrandAsync(brand.Id);

            return new StoreDTO
            {
                Name = brand.Name,
                Slug = brand.Slug,
                Products = products.Select(p => new ProductDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    ImageUrl = p.ImageUrl
                }).ToList()
            };
        }
    }
}
