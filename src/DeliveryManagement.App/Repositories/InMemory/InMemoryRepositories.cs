using DeliveryManagement.App.Models;

namespace DeliveryManagement.App.Repositories.InMemory;

public sealed class InMemoryCustomerRepository : InMemoryRepository<Customer>, ICustomerRepository
{
    protected override string GetId(Customer e) => e.Id;
    protected override string IdPrefix => "C";
}

public sealed class InMemoryOrderRepository : InMemoryRepository<Order>, IOrderRepository
{
    protected override string GetId(Order e) => e.Id;
    protected override string IdPrefix => "ORD";
}

public sealed class InMemoryShipperRepository : InMemoryRepository<Shipper>, IShipperRepository
{
    protected override string GetId(Shipper e) => e.Id;
    protected override string IdPrefix => "S";
}

public sealed class InMemoryTaskRepository : InMemoryRepository<DeliveryTask>, ITaskRepository
{
    protected override string GetId(DeliveryTask e) => e.Id;
    protected override string IdPrefix => "TSK";
}

public sealed class InMemoryTrackingRepository : InMemoryRepository<TrackingEvent>, ITrackingRepository
{
    protected override string GetId(TrackingEvent e) => e.Id;
    protected override string IdPrefix => "TRK";
}

public sealed class InMemoryPaymentRepository : InMemoryRepository<Payment>, IPaymentRepository
{
    protected override string GetId(Payment e) => e.Id;
    protected override string IdPrefix => "PAY";
}

public sealed class InMemoryInvoiceRepository : InMemoryRepository<Invoice>, IInvoiceRepository
{
    protected override string GetId(Invoice e) => e.Id;
    protected override string IdPrefix => "INV";
}
