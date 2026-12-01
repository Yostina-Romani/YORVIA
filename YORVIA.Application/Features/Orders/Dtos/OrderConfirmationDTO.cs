namespace YORVIA.YORVIA.Application.Features.Orders.Dtos
{
    public class OrderConfirmationDTO
    {

        public Guid OrderId { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
