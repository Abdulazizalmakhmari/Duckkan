using System;
using System.Collections.Generic;
using System.Text;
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

        return services;
    }
}

