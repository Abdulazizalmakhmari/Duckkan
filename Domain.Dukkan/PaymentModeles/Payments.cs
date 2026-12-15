using System;
using Domain.Dukkan.Modeles.OrderModeles;

namespace Domain.Dukkan.Modeles.PaymentModeles
{
    public class Payments : Baseclass
    {
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        public decimal Amount { get; set; }
        public PaymentMethod Method { get; set; }
        public DateTime PaidAt { get; set; }
    }
}