using Application.Dukkan.DTOS;
using Application.Dukkan.Interfaces;
using Application.Dukkan.Mappings;
using Domain.Dukkan.Modeles.Users;

namespace Application.Dukkan.Services;

public class CustomerService : ICustomerService
{
    private readonly IGenericRepository<Customer> _customers;

    public CustomerService(IGenericRepository<Customer> customers)
    {
        _customers = customers;
    }

    public async Task<IReadOnlyList<CustomerDto>> GetAllAsync()
    {
        var list = await _customers.GetAllAsync();

        return list.Select(c => c.ToDto()).ToList();
    }

    public async Task<CustomerDto?> GetByIdAsync(int id)
    {
        var customer = await _customers.GetByIdAsync(id);

        return customer?.ToDto();
    }
}