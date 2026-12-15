using System.Collections.Generic;
using Domain.Dukkan.Modeles.OrderModeles;

namespace Domain.Dukkan.Modeles.ProductModeles
{
    public class Products : Baseclass
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public ICollection<OrderItems> OrderItems { get; set; }
            = new List<OrderItems>();
    }
}