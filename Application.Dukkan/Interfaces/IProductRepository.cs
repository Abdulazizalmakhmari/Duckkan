using Application.Dukkan.Common;
using Domain.Dukkan.Modeles.ProductModeles;

namespace Application.Dukkan.Interfaces;

public interface IProductRepository
    : IGenericRepository<Products>
{
    Task<PagedResult<Products>> GetPagedAsync(
        PaginationParams p);
}