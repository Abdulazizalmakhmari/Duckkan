using System;
using System.Collections.Generic;
using System.Text;
using Application.Dukkan.Interfaces;
using Domain.Dukkan.Modeles;
using Infastructure.Dukkan.Data;
using Microsoft.EntityFrameworkCore;

namespace Infastructure.Dukkan.Repositories;

public class GenericRepository<T> : IRepository<T>
    where T : Baseclass
{
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    protected virtual IQueryable<T> Query()
    {
        return _dbSet;
    }

    public virtual async Task<IReadOnlyList<T>> GetAllAsync()
    {
        return await Query().ToListAsync();
    }

    public virtual async Task<T?> GetByIdAsync(int id)
    {
        return await Query()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public void Delete(T entity)
    {
        _dbSet.Remove(entity);
    }

    public Task<int> SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}