using Core;

namespace Shop.Bll.Repositories;

public interface IRepository<T> where T : IPrimary
{
    T? Read(long id);
    List<T>? ReadAll();
    void Update(T updated);
    void Delete(long id);
}
