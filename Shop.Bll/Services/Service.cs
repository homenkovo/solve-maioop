using Core;
using Shop.Bll.Repositories;

namespace Shop.Bll.Services;

public class Service<T> : IService<T> where T : class, IPrimary
{
    private IRepository<T> _repository;
    public Service(IRepository<T> dataRepository)
    {
        _repository = dataRepository;
    }
    public List<T> GetAll()
    {
        return (_repository.ReadAll() as List<T>) ?? new List<T>();
    }
    public T? GetById(long id)
    {
        return _repository.Read(id);
    }
    public T Add(T toCreate)
    {
        T toReturn = _repository.Read(toCreate.Id) as T ?? toCreate;
        _repository.Update(toReturn);
        return toReturn;
    }
    public void Update(T updated)
    {
        if (_repository.Read(updated.Id) is not null)
        {
            _repository.Update(updated);
        }
    }
    public bool Delete(long id)
    {
        _repository.Delete(id);
        return true;
    }
}

