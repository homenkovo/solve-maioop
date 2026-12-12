using Shop.Bll.Entities;
using Shop.Dal.Entities;

namespace Shop.Mapping.Mappers;

public class GoodMapper : IMapper<GoodBlo, GoodDao>
{
    public GoodBlo ToBlo(GoodDao dao) => new(dao.Id, dao.Name, dao.Code);
    public GoodDao ToDao(GoodBlo blo) => new(blo.Id, blo.Name, blo.Code);
}

