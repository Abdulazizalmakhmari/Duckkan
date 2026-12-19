using System;
using System.Collections.Generic;
using System.Text;
using Application.Dukkan.DTOS;
using Domain.Dukkan.Modeles.ProductModeles;

namespace Application.Dukkan.Mappings;

public static class CategoryMappings
{
    public static CategoryDto ToDto(this Category category)
    {
        return new CategoryDto(
            category.Id,
            category.Name,
            category.Description
        );
    }
}