using OOP_CK.Enums;
using OOP_CK.Models;

namespace OOP_CK.Repositories;

public interface IShipperRepository : IRepository<Shipper, string>
{
    IReadOnlyList<Shipper> FindByStatus(ShipperStatus status);
}
