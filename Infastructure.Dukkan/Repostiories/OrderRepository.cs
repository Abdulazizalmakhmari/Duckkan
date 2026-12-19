using Application.Dukkan.Interfaces;
using Domain.Dukkan.Modeles.OrderModeles;
using Infastructure.Dukkan.Data;
using Microsoft.EntityFrameworkCore;

namespace Infastructure.Dukkan.Repositories;

public class OrderRepository
    : GenericRepository<Order>, IOrderRepository
{
    public OrderRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public override async Task<Order?> GetByIdAsync(int id)
    {
        return await _set
            .Include(o => o.Items)
            .Include(o => o.Payment)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<IReadOnlyList<Order>> GetByUserIdAsync(
        string userId)
    {
        return await _set
            .AsNoTracking()
            .Where(o => o.Customer.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
    }
}