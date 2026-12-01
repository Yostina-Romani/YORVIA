using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YORVIA.YORVIA.Application.Features.Products.DTOs;
using YORVIA.YORVIA.Application.Features.Products.Interfaces;

namespace YORVIA.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        private Guid? GetBrandId()
        {
            var value = User.FindFirst("brand_id")?.Value;
            return Guid.TryParse(value, out var id) ? id : null;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductRequestDTO model)
        {
            var brandId = GetBrandId();
            if (brandId == null) return Forbid();

            var product = await _productService.CreateAsync(brandId.Value, model);
            return Ok(product);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var brandId = GetBrandId();
            if (brandId == null) return Forbid();

            var products = await _productService.GetAllAsync(brandId.Value);
            return Ok(products);
        }


        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdateProductRequestDTO model)
        {
            var brandId = GetBrandId();
            if (brandId == null) return Forbid();

            var product = await _productService.UpdateAsync(brandId.Value, id, model);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var brandId = GetBrandId();
            if (brandId == null) return Forbid();

            var deleted = await _productService.DeleteAsync(brandId.Value, id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}