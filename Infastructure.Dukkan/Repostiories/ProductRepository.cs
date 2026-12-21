using Application.Dukkan.Common;
using Application.Dukkan.Interfaces;
using Application.Dukkan.Specifications;
using Domain.Dukkan.Modeles.ProductModeles;
using Infastructure.Dukkan.Data;
using Microsoft.EntityFrameworkCore;

namespace Infastructure.Dukkan.Repositories;

public class ProductRepository
    : GenericRepository<Products>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public override async Task<IReadOnlyList<Products>> GetAllAsync()
    {
        return await _set.Include(p => p.Category)
            .ToListAsync();
    }

    public override async Task<Products?> GetByIdAsync(int id)
    {
        return await _set.Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<PagedResult<Products>> GetPagedAsync(
        PaginationParams p)
    {
        var specification = new ProductSpecification(p);

        var result = await base
            .GetBySpecificationAsync(specification);

        return new PagedResult<Products>
        {
            Items = result.Items,
            TotalCount = result.TotalCount,
            PageNumber = p.PageNumber,
            PageSize = p.PageSize
        };
    }
}