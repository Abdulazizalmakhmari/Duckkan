using Domain.Dukkan.Modeles.ProductModeles;

namespace Domain.Dukkan.Modeles.OrderModeles
{
    public class OrderItems : Baseclass
    {
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        public int ProductId { get; set; }
        public Products Product { get; set; } = null!;

        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}

