using System;
using System.Collections.Generic;
using System.Text;
using Domain.Dukkan.Modeles.OrderModeles;

namespace Application.Dukkan.Interfaces;

public interface IOrderRepository
    : IGenericRepository<Order>
{
    Task<IReadOnlyList<Order>> GetByUserIdAsync(
        string userId);
}