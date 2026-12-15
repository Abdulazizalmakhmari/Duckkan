using System;
using System.Collections.Generic;
using System.Text;
using Application.Dukkan.Interfaces;
using Domain.Dukkan.Modeles.ProductModeles;
using Infastructure.Dukkan.Data;

namespace Infastructure.Dukkan.Repositories;

public class CategoryRepository
    : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(ApplicationDbContext context)
        : base(context)
    {
    }
}