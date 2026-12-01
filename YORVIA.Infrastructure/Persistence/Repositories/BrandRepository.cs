using Microsoft.EntityFrameworkCore;
using YORVIA.Infrastructure.Persistence;
using YORVIA.YORVIA.Application.Features.Store.InterfacesRepositories;
using YORVIA.YORVIA.Domain.Entities;

namespace YORVIA.YORVIA.Infrastructure.Persistence.Repositories
{
    public class BrandRepository : IBrandRepository
    {
        private readonly YORVIADbContext _context;
        public BrandRepository(YORVIADbContext context) => _context = context;

        public async Task<Brand?> GetBySlugAsync(string slug)
            => await _context.brands.FirstOrDefaultAsync(b => b.Slug == slug.ToLower());
    }
}
