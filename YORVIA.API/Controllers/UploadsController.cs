using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using YORVIA.YORVIA.Application.Abstractions.Storage;

namespace YORVIA.YORVIA.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UploadsController : ControllerBase
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxSizeBytes = 5 * 1024 * 1024; // 5 MB

        private readonly IImageStorage _storage;
        public UploadsController(IImageStorage storage) => _storage = storage;

        [HttpPost("image")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            var value = User.FindFirst("brand_id")?.Value;
            if (!Guid.TryParse(value, out var brandId)) return Forbid();

            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            if (file.Length > MaxSizeBytes)
                return BadRequest("File is too large (max 5 MB).");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
                return BadRequest("Only jpg, png and webp images are allowed.");

            await using var stream = file.OpenReadStream();
            var url = await _storage.SaveAsync(brandId, stream, extension);

            return Ok(new { url });
        }
    }
}
