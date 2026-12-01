using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using YORVIA.YORVIA.Application.Features.Orders.Dtos;
using YORVIA.YORVIA.Application.Features.Orders.Interfaces;
using YORVIA.YORVIA.Application.Features.Store.Interfaces;

namespace YORVIA.YORVIA.API.Controllers
{
    [Route("api/store")]
    [ApiController]
    [AllowAnonymous]
    public class StoreController : ControllerBase
    {
        private readonly IStoreService _storeService;
        private readonly IOrderService _orderService;

        public StoreController(IStoreService storeService, IOrderService orderService)
        {
            _storeService = storeService;
            _orderService = orderService;
        }
        [HttpGet("{slug}")]
        public async Task<IActionResult> GetBySlug(string slug)
        {
            var store = await _storeService.GetBySlugAsync(slug);
            if (store == null) return NotFound();
            return Ok(store);
        }

        [HttpPost("{slug}/orders")]
        [EnableRateLimiting("public-orders")]
        public async Task<IActionResult> CreateOrder(string slug, CreateOrderRequestDTO model)
        {
            var (result, error) = await _orderService.CreateAsync(slug, model);

            if (error == "STORE_NOT_FOUND") return NotFound();
            if (error != null) return BadRequest(error);

            return Ok(result);
        }
    }
    
}
