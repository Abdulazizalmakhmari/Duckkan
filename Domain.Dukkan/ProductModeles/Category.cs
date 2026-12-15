using System.Collections.Generic;

namespace Domain.Dukkan.Modeles.ProductModeles
{
    public class Category : Baseclass
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public ICollection<Products> Products { get; set; }
            = new List<Products>();
    }
}