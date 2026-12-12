using Microsoft.EntityFrameworkCore;
using Shop.Dal.Entities;

namespace Shop.Dal.Repositories;

public sealed class ShopEntityContext : DbContext {
    public string DataSource { get; private set; }

    public DbSet<ClientDao> Clients { get; set; }
    public DbSet<GoodDao> Goods { get; set; }
    public DbSet<ShopDao> Shops { get; set; }

    public ShopEntityContext(string source) {
        DataSource = source;
        Database?.EnsureCreated();
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
        optionsBuilder.UseSqlite($"Data Source={DataSource}");
}

