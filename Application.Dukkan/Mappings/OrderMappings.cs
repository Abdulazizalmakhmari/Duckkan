using System;
using System.Collections.Generic;
using System.Text;
using Application.Dukkan.DTOS;
using Domain.Dukkan.Modeles.OrderModeles;

namespace Application.Dukkan.Mappings;

public static class OrderMappings
{
    public static OrderDto ToDto(this Order order)
    {
        return new OrderDto(
            order.Id,
            order.OrderDate,
            order.Status.ToString(),
            order.TotalAmount);
    }
}
