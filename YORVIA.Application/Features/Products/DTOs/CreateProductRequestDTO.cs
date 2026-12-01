using System.ComponentModel.DataAnnotations;

namespace YORVIA.YORVIA.Application.Features.Products.DTOs
{
    public class CreateProductRequestDTO
    {

        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        [Range(0.01, 1000000)]
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
    }
}
