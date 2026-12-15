using Domain.Dukkan.Modeles.OrderModeles;
using Domain.Dukkan.Modeles.PaymentModeles;
using Domain.Dukkan.Modeles.ProductModeles;
using Domain.Dukkan.Modeles.Users;
using Domain.Dukkan.Modeles.Users;
using Microsoft.EntityFrameworkCore;

namespace Infastructure.Dukkan.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Products> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItems> OrderItems { get; set; }
        public DbSet<Payments> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>()
                .HasMany(x => x.Products)
                .WithOne(x => x.Category)
                .HasForeignKey(x => x.CategoryId);

            modelBuilder.Entity<Customer>()
                .HasMany(x => x.Orders)
                .WithOne(x => x.Customer)
                .HasForeignKey(x => x.CustomerId);

            modelBuilder.Entity<Order>()
                .HasMany(x => x.Items)
                .WithOne(x => x.Order)
                .HasForeignKey(x => x.OrderId);

            modelBuilder.Entity<Products>()
                .HasMany(x => x.OrderItems)
                .WithOne(x => x.Product)
                .HasForeignKey(x => x.ProductId);

            modelBuilder.Entity<Order>()
                .HasOne(x => x.Payment)
                .WithOne(x => x.Order)
                .HasForeignKey<Payments>(x => x.OrderId);

            modelBuilder.Entity<Products>()
                .Property(x => x.Price)
                .HasPrecision(18, 3);

            modelBuilder.Entity<Order>()
                .Property(x => x.TotalAmount)
                .HasPrecision(18, 3);

            modelBuilder.Entity<OrderItems>()
                .Property(x => x.UnitPrice)
                .HasPrecision(18, 3);

            modelBuilder.Entity<Payments>()
                .Property(x => x.Amount)
                .HasPrecision(18, 3);
        }
    }
}
