namespace YORVIA.YORVIA.Domain.Entities
{

    public class OrderItem
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = null!;

        public Guid ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public string ProductName { get; set; } = string.Empty;  // نسخة وقت الطلب
        public decimal UnitPrice { get; set; }                    // نسخة وقت الطلب
        public int Quantity { get; set; }
    }
}
