using System;
using System.Collections.Generic;
using System.Text;
using Domain.Dukkan.Modeles.ProductModeles;
namespace Application.Dukkan.Interfaces;

public interface IProductRepository
{
    Task<IReadOnlyList<Products>> GetAllAsync();

    Task<Products?> GetByIdAsync(int id);

    Task AddAsync(Products product);

    void Update(Products product);

    void Delete(Products product);

    Task<int> SaveChangesAsync();

}
