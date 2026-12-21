using Application.Dukkan.Interfaces;
using Application.Dukkan.Specifications;
using Domain.Dukkan.Modeles;
using Infastructure.Dukkan.Data;
using Infastructure.Dukkan.Specifications;
using Microsoft.EntityFrameworkCore;

namespace Infastructure.Dukkan.Repositories;

public class GenericRepository<T> : IGenericRepository<T>
    where T : Baseclass
{
    protected readonly ApplicationDbContext _context;

    protected readonly DbSet<T> _set;

    public GenericRepository(ApplicationDbContext context)
    {
        _context = context;
        _set = context.Set<T>();
    }

    public virtual async Task<IReadOnlyList<T>> GetAllAsync()
        => await _set.ToListAsync();

    public virtual async Task<T?> GetByIdAsync(int id)
        => await _set.FindAsync(id);

    public async Task AddAsync(T entity)
        => await _set.AddAsync(entity);

    public void Update(T entity)
        => _set.Update(entity);

    public void Delete(T entity)
        => _set.Remove(entity);

    public Task<int> SaveChangesAsync()
        => _context.SaveChangesAsync();

    public async Task<(List<T> Items, int TotalCount)>
        GetBySpecificationAsync(
            ISpecification<T> specification)
    {
        var query = _set.AsNoTracking();

        var totalCount = await SpecificationEvaluator<T>
            .GetQuery(query, specification, true)
            .CountAsync();

        if (specification.Take.HasValue &&
            specification.Skip >= totalCount)
        {
            return (new List<T>(), totalCount);
        }

        var items = await SpecificationEvaluator<T>
            .GetQuery(query, specification)
            .ToListAsync();

        return (items, totalCount);
    }
}