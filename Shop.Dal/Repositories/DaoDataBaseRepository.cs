using Microsoft.EntityFrameworkCore;
using Core;
using Shop.Dal.Entities;

namespace Shop.Dal.Repositories;

public class DaoDataBaseRepository<T> : IDaoRepository<T> where T : class, IPrimary
{
    public ShopEntityContext Context { get; }

    public DaoDataBaseRepository(ShopEntityContext context)
    {
        Context = context;
    }

    private Object GetDbSet()
    {
        switch (typeof(T)) { 
            case Type t when t == typeof(ClientDao):
                return Context.Clients;
            case Type t when t == typeof(GoodDao):
                return Context.Goods;
            case Type t when t == typeof(ShopDao):
                return Context.Shops;
            default:
                return null!;
        }
    }

    public void Create() {}

    public T? Read(long id)
    {
        return (GetDbSet() as DbSet<T>)!.Find(id);
    }

    public List<T> ReadAll()
    {
        return new List<T>(from table in (GetDbSet() as DbSet<T>)! select table);
    }

    public void Update(T updated)
    {
        T? old = Read(updated.Id);
        if (Read(updated.Id) is T t)
        {
            (GetDbSet() as DbSet<T>)!.Remove(t);
        }
        (GetDbSet() as DbSet<T>)!.Add(updated);
        Context.SaveChanges();
    }

    public void Delete(long id)
    {
        if (Read(id) is T t) {
            (GetDbSet() as DbSet<T>)!.Remove(t);
            Context.SaveChanges();
        }
    }
}
