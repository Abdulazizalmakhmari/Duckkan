using Application.Dukkan.Specifications;
using Domain.Dukkan.Modeles;

namespace Application.Dukkan.Interfaces;

public interface IGenericRepository<T> where T : Baseclass
{
    Task<IReadOnlyList<T>> GetAllAsync();

    Task<T?> GetByIdAsync(int id);

    Task AddAsync(T entity);

    void Update(T entity);

    void Delete(T entity);

    Task<int> SaveChangesAsync();

    Task<(List<T> Items, int TotalCount)>
        GetBySpecificationAsync(
            ISpecification<T> specification);
}