using Core;
using Shop.Dal.Repositories;
using Shop.Bll.Repositories;
using Shop.Mapping.Mappers;

namespace Shop.Mapping.Repositories;

public class RepositoryAdapter<T, U> : IRepository<T> where T : class, IPrimary where U : class, IPrimary
{
    private readonly IDaoRepository<U> _repository;
    private readonly IMapper<T, U> _mapper;

    public RepositoryAdapter(IDaoRepository<U> repository, IMapper<T, U> mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public List<T>? ReadAll() => _repository.ReadAll()?.Select(_mapper.ToBlo)?.ToList();

    public T? Read(long id)
    {
        U? entity = _repository.Read(id);
        return entity is null ? null : _mapper.ToBlo(entity);
    }

    public void Update(T entity) => _repository.Update(_mapper.ToDao(entity));
    public void Delete(long id) => _repository.Delete(id);
}

