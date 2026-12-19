using System;
using System.Collections.Generic;
using System.Text;
using Application.Dukkan.DTOS;

namespace Application.Dukkan.Interfaces;

public interface IOrderService
{
    Task<IReadOnlyList<OrderDto>> GetMineAsync(
        string userId);
}