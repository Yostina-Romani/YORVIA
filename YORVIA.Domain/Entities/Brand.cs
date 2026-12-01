namespace YORVIA.YORVIA.Domain.Entities
{
    public class Brand
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;   // الاسم الظاهر
        public string Slug { get; set; } = string.Empty;   // للرابط
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
