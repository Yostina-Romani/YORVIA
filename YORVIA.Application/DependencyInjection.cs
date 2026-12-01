using YORVIA.Application.Features.Authentication.Interfaces;
using YORVIA.Application.Features.Authentication.Services;
using Microsoft.Extensions.DependencyInjection;
using YORVIA.YORVIA.Application.Features.Products.Interfaces;
using YORVIA.YORVIA.Application.Features.Products.Services;
using YORVIA.YORVIA.Infrastructure.Persistence.Repositories;
using YORVIA.YORVIA.Application.Features.Products.InterfacesRepositories;
namespace YORVIA.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<ILoginServise, LoginService>();
            services.AddScoped<IRegisterService, RegisterService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IProductRepository, ProductRepository>();
            return services;
        }

    }
}
