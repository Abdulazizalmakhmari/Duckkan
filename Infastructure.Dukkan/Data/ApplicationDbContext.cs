using Domain.Dukkan.Modeles.OrderModeles;
using Domain.Dukkan.Modeles.PaymentModeles;
using Domain.Dukkan.Modeles.ProductModeles;
using Domain.Dukkan.Modeles.Users;
using Infastructure.Dukkan.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infastructure.Dukkan.Data;

public class ApplicationDbContext : IdentityDbContext<AppUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Products> Products => Set<Products>();

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItems> OrderItems => Set<OrderItems>();

    public DbSet<Payments> Payments => Set<Payments>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
    }
}