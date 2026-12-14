using Domain.Dukkan.Modeles;
using Domain.Dukkan.Modeles.OrderModeles;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Dukkan.ProductModeles
{
    public class Products :Baseclass
    {
        public string Name { get; set; } 
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }

        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public Category Category { get; set; } = null!;

        public ICollection<Order> Order { get; set; }
= new List<Order>();
    }
}
