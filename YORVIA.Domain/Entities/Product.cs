namespace YORVIA.YORVIA.Domain.Entities
{
    
        public class Product
        {
            public Guid Id { get; set; }
            public Guid BrandId { get; set; }
            public Brand Brand { get; set; } = null!;

            public string Name { get; set; } = string.Empty;
            public string? Description { get; set; }
            public decimal Price { get; set; }
            public string? ImageUrl { get; set; }
            public bool IsActive { get; set; } = true;
            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        }
}
