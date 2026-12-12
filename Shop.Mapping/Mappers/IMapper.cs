namespace Shop.Mapping.Mappers;

public interface IMapper<T, U>
{
    T ToBlo(U dao);
    U ToDao(T blo);
}

