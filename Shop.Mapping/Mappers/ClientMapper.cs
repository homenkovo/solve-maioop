using Shop.Bll.Entities;
using Shop.Dal.Entities;

namespace Shop.Mapping.Mappers;

public class ClientMapper : IMapper<ClientBlo, ClientDao>
{
    public ClientBlo ToBlo(ClientDao dao) => new(dao.Id, dao.FirstName, dao.LastName, dao.Patronymic, dao.Birthday);
    public ClientDao ToDao(ClientBlo blo) => new(blo.Id, blo.FirstName, blo.LastName, blo.Patronymic, blo.Birthday);
}

