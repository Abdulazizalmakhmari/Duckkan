using System.Collections.Generic;
using Domain.Dukkan.Modeles.OrderModeles;

namespace Domain.Dukkan.Modeles.Users;

public class Customer : Baseclass
{
    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public string? UserId { get; set; }

    public ICollection<Order> Orders { get; set; }
        = new List<Order>();
}