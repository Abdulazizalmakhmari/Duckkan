using System;
using System.Collections.Generic;
using System.Text;
using Application.Dukkan.DTOS;

namespace Application.Dukkan.Interfaces;

public interface ICustomerService
{
    Task<IReadOnlyList<CustomerDto>> GetAllAsync();

    Task<CustomerDto?> GetByIdAsync(int id);
}