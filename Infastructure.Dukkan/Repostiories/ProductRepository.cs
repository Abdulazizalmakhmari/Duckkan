using Application.Dukkan.Common;
using Application.Dukkan.Interfaces;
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
        IQueryable<Products> query = _set
            .AsNoTracking()
            .Include(x => x.Category);

        if (!string.IsNullOrWhiteSpace(p.Search))
        {
            query = query.Where(x =>
                x.Name.Contains(p.Search));
        }

        var total = await query.CountAsync();

        var offset = (long)(p.PageNumber - 1) * p.PageSize;

        var items = offset >= total
            ? new List<Products>()
            : await query
                .OrderBy(x => x.Name)
                .ThenBy(x => x.Id)
                .Skip((int)offset)
                .Take(p.PageSize)
                .ToListAsync();

        return new PagedResult<Products>
        {
            Items = items,
            TotalCount = total,
            PageNumber = p.PageNumber,
            PageSize = p.PageSize
        };
    }
}