using System;
using System.Collections.Generic;
using System.Text;
using Application.Dukkan.Interfaces;
using Infastructure.Dukkan.Data;
using Infastructure.Dukkan.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infastructure.Dukkan;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped(
            typeof(IRepository<>),
            typeof(GenericRepository<>));

        services.AddScoped<IProductRepository, ProductRepository>();

        services.AddScoped<ICategoryRepository, CategoryRepository>();

        return services;
    }
}