using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using YORVIA.Application.Abstractions.Authentication;
using YORVIA.Infrastructure.Identity;
using YORVIA.Infrastructure.Persistence;
using YORVIA.YORVIA.API.Services;
using YORVIA.YORVIA.Application.Abstractions.Storage;
using YORVIA.YORVIA.Application.Features.Orders.Interfaces;
using YORVIA.YORVIA.Application.Features.Orders.InterfacesRepositories;
using YORVIA.YORVIA.Application.Features.Orders.Services;
using YORVIA.YORVIA.Application.Features.Store.Interfaces;
using YORVIA.YORVIA.Application.Features.Store.InterfacesRepositories;
using YORVIA.YORVIA.Application.Features.Store.Services;
using YORVIA.YORVIA.Infrastructure.Persistence.Repositories;


namespace YORVIA.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddDbContext<YORVIADbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });

            services.AddIdentityCore<ApplicationUser>().AddRoles<IdentityRole>().AddEntityFrameworkStores<YORVIADbContext>();
            services.AddScoped<IBrandRepository, BrandRepository>();
            services.AddScoped<IStoreService, StoreService>();
            services.AddScoped<IIdentityService, IdentityService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IImageStorage, LocalImageStorage>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddCors(options =>
    options.AddPolicy("storefront", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                options.AddPolicy("public-orders", httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 5,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0
                        }));

                options.AddPolicy("auth", httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 10,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0
                        }));
            });
            return services;
        }
    }
}
