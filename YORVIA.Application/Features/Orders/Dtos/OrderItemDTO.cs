namespace YORVIA.YORVIA.Application.Features.Orders.Dtos
{
    public class OrderItemDTO
    {
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
    }
}
