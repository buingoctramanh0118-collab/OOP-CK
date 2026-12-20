using System.Globalization;
using OOP_CK.Enums;
using OOP_CK.Exceptions;
using OOP_CK.Models;

namespace OOP_CK.Repositories.Csv;

public class CsvTaskRepository : CsvRepositoryBase<DeliveryTask, string>, ITaskRepository
{
    private const string Header = "TaskId,OrderId,ShipperId,AssignedAt,Attempts";

    private readonly IOrderRepository _orderRepository;
    private readonly IShipperRepository _shipperRepository;

    public CsvTaskRepository(string dataDir, IOrderRepository orderRepository, IShipperRepository shipperRepository)
        : base(Path.Combine(dataDir, "tasks.csv"), Header, t => t.TaskId)
    {
        _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
        _shipperRepository = shipperRepository ?? throw new ArgumentNullException(nameof(shipperRepository));
        LoadFromFile();
    }

    public DeliveryTask? FindByOrderId(string orderId)
        => Store.Values.FirstOrDefault(t => string.Equals(t.Order.OrderId, orderId, StringComparison.OrdinalIgnoreCase));

    public IReadOnlyList<DeliveryTask> FindByShipperId(string shipperId)
        => Store.Values
            .Where(t => string.Equals(t.Shipper.Id, shipperId, StringComparison.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();

    protected override DeliveryTask ParseRow(string[] cols, int lineNumber)
    {
        if (cols.Length < 4)
        {
            throw new DataAccessException($"Dòng {lineNumber} trong tasks.csv thiếu cột.");
        }

        Order order = _orderRepository.FindById(cols[1])
            ?? throw new DataAccessException($"Dòng {lineNumber} trong tasks.csv: không tìm thấy đơn '{cols[1]}'.");
        Shipper shipper = _shipperRepository.FindById(cols[2])
            ?? throw new DataAccessException($"Dòng {lineNumber} trong tasks.csv: không tìm thấy shipper '{cols[2]}'.");

        DateTime assignedAt = ParseDateTime(cols[3], lineNumber, "AssignedAt");
        var attempts = new List<DeliveryAttempt>();

        if (cols.Length >= 5 && !string.IsNullOrWhiteSpace(cols[4]))
        {
            foreach (string entry in cols[4].Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                string[] parts = entry.Split('|');
                if (parts.Length < 3)
                {
                    continue;
                }

                int attemptNo = ParseInt(parts[0], lineNumber, "AttemptNo");
                DateTime time = ParseDateTime(parts[1], lineNumber, "AttemptTime");
                bool success = bool.Parse(parts[2]);
                FailureReason? reason = !success && parts.Length >= 4 && !string.IsNullOrWhiteSpace(parts[3])
                    ? ParseEnum<FailureReason>(parts[3], lineNumber, "FailureReason")
                    : null;

                attempts.Add(new DeliveryAttempt(attemptNo, time, success, reason));
            }
        }

        return new DeliveryTask(cols[0], order, shipper, assignedAt, attempts);
    }

    protected override string[] FormatRow(DeliveryTask entity)
    {
        string attempts = string.Join(";", entity.Attempts.Select(a =>
            $"{a.AttemptNo}|{a.Time.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture)}|{a.Success.ToString(CultureInfo.InvariantCulture)}|{a.Reason?.ToString() ?? string.Empty}"));

        return
        [
            entity.TaskId,
            entity.Order.OrderId,
            entity.Shipper.Id,
            entity.AssignedAt.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture),
            attempts
        ];
    }
}
