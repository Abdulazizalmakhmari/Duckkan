using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Dukkan.Modeles.OrderModeles.OrderEnums
{
    public enum OrderStatus
    {
        Pending,
        Paid,
        Shipped,
        Delivered,
        Cancelled
    }
}