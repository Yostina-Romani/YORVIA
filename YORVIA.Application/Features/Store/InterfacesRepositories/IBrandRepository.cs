using YORVIA.YORVIA.Domain.Entities;

namespace YORVIA.YORVIA.Application.Features.Store.InterfacesRepositories
{
    public interface IBrandRepository
    {
        Task<Brand?> GetBySlugAsync(string slug);

    }
}
