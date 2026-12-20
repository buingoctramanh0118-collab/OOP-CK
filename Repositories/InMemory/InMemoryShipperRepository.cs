using OOP_CK.Enums;
using OOP_CK.Models;

namespace OOP_CK.Repositories.InMemory;

public class InMemoryShipperRepository : InMemoryRepository<Shipper, string>, IShipperRepository
{
    public InMemoryShipperRepository() : base(s => s.Id) { }

    public IReadOnlyList<Shipper> FindByStatus(ShipperStatus status)
        => Store.Values.Where(s => s.Status == status).ToList().AsReadOnly();
}
