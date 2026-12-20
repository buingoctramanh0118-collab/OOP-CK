using OOP_CK.Models;

namespace OOP_CK.Repositories.InMemory;

public class InMemoryTaskRepository : InMemoryRepository<DeliveryTask, string>, ITaskRepository
{
    public InMemoryTaskRepository() : base(t => t.TaskId) { }

    public DeliveryTask? FindByOrderId(string orderId)
        => Store.Values.FirstOrDefault(t => string.Equals(t.Order.OrderId, orderId, StringComparison.OrdinalIgnoreCase));

    public IReadOnlyList<DeliveryTask> FindByShipperId(string shipperId)
        => Store.Values
            .Where(t => string.Equals(t.Shipper.Id, shipperId, StringComparison.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();
}
