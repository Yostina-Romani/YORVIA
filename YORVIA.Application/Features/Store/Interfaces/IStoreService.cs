using YORVIA.YORVIA.Application.Features.Store.Dtos;

namespace YORVIA.YORVIA.Application.Features.Store.Interfaces
{
    public interface IStoreService
    {
        Task<StoreDTO?> GetBySlugAsync(string slug);

    }
}
