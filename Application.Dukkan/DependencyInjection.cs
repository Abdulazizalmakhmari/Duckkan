using Application.Dukkan.Interfaces;
using Application.Dukkan.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Dukkan;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();

        services.AddScoped<ICategoryService, CategoryService>();

        services.AddScoped<ICustomerService, CustomerService>();

        services.AddScoped<IOrderService, OrderService>();

        return services;
    }
}