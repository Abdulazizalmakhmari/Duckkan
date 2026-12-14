using Domain.Dukkan.Modeles;
using Domain.Dukkan.ProductModeles;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Dukkan.Modeles.OrderModeles
{
    public class OrderItems : Baseclass
    {

        public int Quantity { get; set; } 
        public int UnitPrice { get; set; }


        
    }
}
