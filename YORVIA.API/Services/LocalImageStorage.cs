using YORVIA.YORVIA.Application.Abstractions.Storage;

namespace YORVIA.YORVIA.API.Services
{
    public class LocalImageStorage : IImageStorage
    {
        private readonly IWebHostEnvironment _env;
        public LocalImageStorage(IWebHostEnvironment env) => _env = env;

        public async Task<string> SaveAsync(Guid brandId, Stream content, string extension)
        {
            var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
            var folder = Path.Combine(webRoot, "uploads", brandId.ToString());
            Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var fullPath = Path.Combine(folder, fileName);

            await using var fileStream = new FileStream(fullPath, FileMode.Create);
            await content.CopyToAsync(fileStream);

            return $"/uploads/{brandId}/{fileName}";
        }
    }
}
