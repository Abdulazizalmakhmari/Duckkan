using System;
using System.Collections.Generic;
using System.Text;
using Application.Dukkan.DTOS;
using Application.Dukkan.Interfaces;
using Application.Dukkan.Mappings;

namespace Application.Dukkan.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orders;

    public OrderService(IOrderRepository orders)
    {
        _orders = orders;
    }

    public async Task<IReadOnlyList<OrderDto>> GetMineAsync(
        string userId)
    {
        var orders = await _orders.GetByUserIdAsync(userId);

        return orders.Select(o => o.ToDto()).ToList();
    }
}