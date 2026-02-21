using Microsoft.EntityFrameworkCore;
using WarehouseApp.Models;

namespace WarehouseApp;

public class AppDbContext : DbContext
{
    public DbSet<Category> Categories { get; set; }
    public DbSet<Material> Materials { get; set; }
    public DbSet<Warehouse> Warehouses { get; set; }
    public DbSet<Stock> Stocks { get; set; }
    public DbSet<Movements> Movements { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public AppDbContext()
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "warehouse.db");
        options.UseSqlite($"Data Source={path}");
    }
}