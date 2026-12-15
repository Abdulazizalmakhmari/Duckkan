using System;
using System.Collections.Generic;
using Domain.Dukkan.Modeles.Users;
using Domain.Dukkan.Modeles.PaymentModeles;
using Domain.Dukkan.Modeles.OrderModeles.OrderEnums;

namespace Domain.Dukkan.Modeles.OrderModeles
{
    public class Order : Baseclass
    {
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public decimal TotalAmount { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        public ICollection<OrderItems> Items { get; set; }
            = new List<OrderItems>();

        public Payments? Payment { get; set; }
    }
}