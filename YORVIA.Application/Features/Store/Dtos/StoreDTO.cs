using YORVIA.YORVIA.Application.Features.Products.DTOs;

namespace YORVIA.YORVIA.Application.Features.Store.Dtos
{
    public class StoreDTO
    {
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public List<ProductDTO> Products { get; set; } = new();
    }
}
