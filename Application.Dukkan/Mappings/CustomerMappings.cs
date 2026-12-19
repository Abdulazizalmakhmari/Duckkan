using System;
using System.Collections.Generic;
using System.Text;
using Application.Dukkan.DTOS;
using Domain.Dukkan.Modeles.Users;

namespace Application.Dukkan.Mappings;

public static class CustomerMappings
{
    public static CustomerDto ToDto(this Customer customer)
    {
        return new CustomerDto(
            customer.Id,
            customer.FullName,
            customer.Email,
            customer.Phone,
            customer.Address
        );
    }
}