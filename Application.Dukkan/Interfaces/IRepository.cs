using System;
using System.Collections.Generic;
using System.Text;
using Domain.Dukkan.Modeles;

namespace Application.Dukkan.Interfaces;

public interface IRepository<T> where T : Baseclass
{
    Task<IReadOnlyList<T>> GetAllAsync();

    Task<T?> GetByIdAsync(int id);

    Task AddAsync(T entity);

    void Update(T entity);

    void Delete(T entity);

    Task<int> SaveChangesAsync();
}