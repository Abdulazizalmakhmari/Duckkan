using Domain.Dukkan.Modeles;
using Domain.Dukkan.Modeles.OrderModeles.OrderEnums;
using Domain.Dukkan.PaymentModeles;
using Domain.Dukkan.ProductModeles;
using Domain.Dukkan.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Dukkan.Modeles.OrderModeles
{
    public class Order : Baseclass
    {
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public decimal TotalAmount { get; set; }

        public int CustomerId { get; set; } 
        public Customer Customer { get; set; } = null!;

        public ICollection<Products> Product { get; set; } // 1 : N
        = new List<Products>();

        public Payments Payment { get; set; }
    }
}
