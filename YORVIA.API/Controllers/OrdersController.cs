using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using YORVIA.YORVIA.Application.Features.Orders.Dtos;
using YORVIA.YORVIA.Application.Features.Orders.Interfaces;
using YORVIA.YORVIA.Domain.Entities;

namespace YORVIA.YORVIA.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrdersController(IOrderService orderService) => _orderService = orderService;

        private Guid? GetBrandId()
        {
            var value = User.FindFirst("brand_id")?.Value;
            return Guid.TryParse(value, out var id) ? id : null;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] OrderStatus? status)
        {
            var brandId = GetBrandId();
            if (brandId == null) return Forbid();
            return Ok(await _orderService.GetAllAsync(brandId.Value, status));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var brandId = GetBrandId();
            if (brandId == null) return Forbid();

            var order = await _orderService.GetByIdAsync(brandId.Value, id);
            return order == null ? NotFound() : Ok(order);
        }

        [HttpPut("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, UpdateOrderStatusRequestDTO model)
        {
            var brandId = GetBrandId();
            if (brandId == null) return Forbid();

            var (result, error) = await _orderService.UpdateStatusAsync(brandId.Value, id, model.Status);
            if (error == "NOT_FOUND") return NotFound();
            if (error != null) return BadRequest(error);
            return Ok(result);
        }
    }
}
