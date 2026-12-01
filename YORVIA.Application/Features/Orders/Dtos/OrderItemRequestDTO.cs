using System.ComponentModel.DataAnnotations;

namespace YORVIA.YORVIA.Application.Features.Orders.Dtos
{
    public class OrderItemRequestDTO
    {
        public Guid ProductId { get; set; }
        [Range(1, 100)]
        public int Quantity { get; set; }
    }
}
