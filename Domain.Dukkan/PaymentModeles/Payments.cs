using Domain.Dukkan.Modeles;
using Domain.Dukkan.Modeles.OrderModeles;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Dukkan.PaymentModeles
{
    public class Payments : Baseclass
    {
        public int Amount { get; set; } 
        public string paymentmothed { get; set; } = null!;

        public DateTime paidAt { get; set; }

        public Order Order { get; set; }

    }
}
