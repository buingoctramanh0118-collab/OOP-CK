using OOP_CK.Models;

namespace OOP_CK.Repositories;

public interface ITaskRepository : IRepository<DeliveryTask, string>
{
    DeliveryTask? FindByOrderId(string orderId);
    IReadOnlyList<DeliveryTask> FindByShipperId(string shipperId);
}
