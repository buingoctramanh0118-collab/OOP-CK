using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Infrastructure;

namespace DeliveryManagement.App.Models;

public sealed class DeliveryTask
{
    private readonly List<DeliveryAttempt> _attempts = new();

    public string Id { get; }
    public string OrderId { get; }
    public string ShipperId { get; }
    public DateTime AssignedAt { get; }
    public DateTime? ClosedAt { get; private set; }
    public decimal Commission { get; private set; }
    public IReadOnlyList<DeliveryAttempt> Attempts => _attempts;

    public DeliveryTask(string id, string orderId, string shipperId, DateTime assignedAt)
    {
        Id = id;
        OrderId = orderId;
        ShipperId = shipperId;
        AssignedAt = assignedAt;
    }

    public bool IsActive => ClosedAt is null;
    public int AttemptCount => _attempts.Count;

    public DeliveryAttempt AddAttempt(bool success, FailureReason reason, DateTime at, int maxAttempts = 3)
    {
        if (_attempts.Count >= maxAttempts)
        {
            throw new BusinessRuleException($"Đã đủ {maxAttempts} lần giao, không thể ghi thêm lần giao nào nữa (BR8).");
        }

        var attempt = new DeliveryAttempt(_attempts.Count + 1, success, reason, at);
        _attempts.Add(attempt);
        return attempt;
    }

    public void RecordCommission(decimal amount)
    {
        if (amount < 0)
        {
            throw new ValidationException("Hoa hồng không được âm.");
        }

        Commission = amount;
    }

    public void Close(DateTime at)
    {
        ClosedAt ??= at;
    }

    internal static DeliveryTask Restore(string id, string orderId, string shipperId, DateTime assignedAt,
        DateTime? closedAt, decimal commission, IEnumerable<DeliveryAttempt> attempts)
    {
        var t = new DeliveryTask(id, orderId, shipperId, assignedAt)
        {
            ClosedAt = closedAt,
            Commission = commission
        };
        t._attempts.AddRange(attempts);
        return t;
    }
}
