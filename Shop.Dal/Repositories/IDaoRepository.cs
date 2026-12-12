using Core;

namespace Shop.Dal.Repositories;

public interface IDaoRepository<T> where T : IPrimary
{
    void Create();
    T? Read(long id);
    List<T>? ReadAll();
    void Update(T updated);
    void Delete(long id);
}
