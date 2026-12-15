using System;
using System.Collections.Generic;
using System.Text;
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

    protected override IQueryable<Products> Query()
    {
        return _dbSet.Include(p => p.Category);
    }
}
