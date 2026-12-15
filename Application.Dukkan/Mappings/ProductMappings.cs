using System;
using System.Collections.Generic;
using System.Text;
using Application.Dukkan.DTOS;
using Domain.Dukkan.Modeles.ProductModeles;

namespace Application.Dukkan.Mappings;

public static class ProductMappings
{
    public static ProductDto ToDto(this Products p)
    {
        return new ProductDto(
            p.Id,
            p.Name,
            p.Description,
            p.Price,
            p.StockQuantity,
            p.Category.Name
        );
    }
}