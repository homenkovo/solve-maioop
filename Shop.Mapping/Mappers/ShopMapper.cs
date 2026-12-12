using Shop.Bll.Entities;
using Shop.Dal.Entities;

namespace Shop.Mapping.Mappers;

public class ShopMapper : IMapper<ShopBlo, ShopDao>
{
    public ShopBlo ToBlo(ShopDao dao) => new(dao.Id, dao.Name, dao.Code);
    public ShopDao ToDao(ShopBlo blo) => new(blo.Id, blo.Name, blo.Code);
}

