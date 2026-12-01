namespace YORVIA.YORVIA.Application.Abstractions.Storage
{
    public interface IImageStorage
    {
        Task<string> SaveAsync(Guid brandId, Stream content, string extension);

    }
}
