using Domain.Dukkan.Modeles;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Dukkan.ProductModeles
{
    public class Category :Baseclass
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public ICollection <Products> Products { get; set; }= new List<Products>();
    }
}
