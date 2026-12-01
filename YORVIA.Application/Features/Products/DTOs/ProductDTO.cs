namespace YORVIA.YORVIA.Application.Features.Products.DTOs
{
    public class ProductDTO
    {

        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
    }
}
