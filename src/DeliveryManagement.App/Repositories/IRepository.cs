using DeliveryManagement.App.Models;

namespace DeliveryManagement.App.Repositories;

public interface IRepository<T, TId>
{
    void Save(T entity);
    T? GetById(TId id);
    IReadOnlyList<T> GetAll();
    bool Exists(TId id);
    TId NextId();
}

public interface ICustomerRepository : IRepository<Customer, string> { }

public interface IOrderRepository : IRepository<Order, string> { }

public interface IShipperRepository : IRepository<Shipper, string> { }

public interface ITaskRepository : IRepository<DeliveryTask, string>
{
    IReadOnlyList<DeliveryTask> GetByOrderId(string orderId) =>
        GetAll().Where(t => t.OrderId == orderId).ToList();

    IReadOnlyList<DeliveryTask> GetActiveByShipper(string shipperId) =>
        GetAll().Where(t => t.ShipperId == shipperId && t.IsActive).ToList();
}

public interface ITrackingRepository : IRepository<TrackingEvent, string>
{
    IReadOnlyList<TrackingEvent> GetByOrderId(string orderId) =>
        GetAll().Where(t => t.OrderId == orderId).OrderBy(t => t.At).ThenBy(t => t.Id).ToList();
}

public interface IPaymentRepository : IRepository<Payment, string>
{
    IReadOnlyList<Payment> GetByOrderId(string orderId) =>
        GetAll().Where(p => p.OrderId == orderId).ToList();
}

public interface IInvoiceRepository : IRepository<Invoice, string>
{
    Invoice? GetByOrderId(string orderId) =>
        GetAll().FirstOrDefault(i => i.OrderId == orderId);
}
