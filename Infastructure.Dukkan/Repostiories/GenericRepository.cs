using System;
using System.Collections.Generic;
using System.Text;
using Application.Dukkan.Interfaces;
using Domain.Dukkan.Modeles;
using Infastructure.Dukkan.Data;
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
}