using Microsoft.EntityFrameworkCore;
using Things.Data.Entities;

namespace Things.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers { get; set; }

    public DbSet<Address> Addresses { get; set; }

    public DbSet<Store> Stores { get; set; }

    public DbSet<Product> Products { get; set; }

    public DbSet<OptionGroup> OptionGroups { get; set; }

    public DbSet<OptionItem> OptionItems { get; set; }

    public DbSet<ProductOptionGroup> ProductOptionGroups { get; set; }

    public DbSet<Cart> Carts { get; set; }

    public DbSet<CartLine> CartLines { get; set; }

    public DbSet<CartLineOption> CartLineOptions { get; set; }

    public DbSet<Driver> Drivers { get; set; }

    public DbSet<CustomerOrder> CustomerOrders { get; set; }

    public DbSet<OrderLine> OrderLines { get; set; }

    public DbSet<OrderLineOption> OrderLineOptions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}