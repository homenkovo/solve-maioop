using Core;

namespace Shop.Bll.Services;

public interface IService<T> where T : IPrimary
{
    
    List<T> GetAll();
    T? GetById(long id);
    T Add(T toCreate);
    void Update(T updated);
    bool Delete(long id);
}

