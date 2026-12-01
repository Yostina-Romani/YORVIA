using System.ComponentModel.DataAnnotations;

namespace YORVIA.YORVIA.Application.Features.Orders.Dtos
{
    public class CreateOrderRequestDTO
    {

        [Required, MaxLength(200)]
        public string CustomerName { get; set; } = string.Empty;
        [Required, MaxLength(30)]
        public string CustomerPhone { get; set; } = string.Empty;
        [Required, MaxLength(500)]
        public string Address { get; set; } = string.Empty;
        [MaxLength(1000)]
        public string? Notes { get; set; }
        [MinLength(1)]
        public List<OrderItemRequestDTO> Items { get; set; } = new();
    }
}
