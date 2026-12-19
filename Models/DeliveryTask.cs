using OOP_CK.Common;
using OOP_CK.Enums;
using OOP_CK.Exceptions;

namespace OOP_CK.Models;
public class DeliveryTask
{
    private readonly List<DeliveryAttempt> _attempts = [];

    public string TaskId { get; }
    public Order Order { get; }
    public Shipper Shipper { get; }
    public DateTime AssignedAt { get; }
    public IReadOnlyList<DeliveryAttempt> Attempts => _attempts.AsReadOnly();

    public DeliveryTask(
        string taskId,
        Order order,
        Shipper shipper,
        DateTime? assignedAt = null,
        IEnumerable<DeliveryAttempt>? initialAttempts = null)
    {
        TaskId = Validator.RequireNonEmpty(taskId, "Mã phiếu giao");
        Order = order ?? throw new ArgumentNullException(nameof(order));
        Shipper = shipper ?? throw new ArgumentNullException(nameof(shipper));
        AssignedAt = assignedAt ?? DateTime.Now;

        if (initialAttempts != null)
        {
            foreach (DeliveryAttempt attempt in initialAttempts)
            {
                _attempts.Add(attempt);
            }
        }
    }

    public int AttemptCount => _attempts.Count;

    public bool CanRetry() => _attempts.Count < AppConfig.Instance.DeliveryMaxAttempts;

    public DeliveryAttempt? LastAttempt() => _attempts.Count > 0 ? _attempts[^1] : null;

    public DeliveryAttempt AddAttempt(bool success, FailureReason? reason, DateTime? time = null)
    {
        int maxAttempts = AppConfig.Instance.DeliveryMaxAttempts;
        if (_attempts.Count >= maxAttempts)
        {
            throw new BusinessRuleException($"Đơn hàng đã đạt tối đa {maxAttempts} lần giao (BR8).");
        }

        if (!success && reason is null)
        {
            throw new ValidationException("Báo giao thất bại bắt buộc phải chọn lý do (BR8).");
        }

        var attempt = new DeliveryAttempt(_attempts.Count + 1, time ?? DateTime.Now, success, reason);
        _attempts.Add(attempt);
        return attempt;
    }

    public override string ToString()
        => $"[{TaskId}] Đơn {Order.OrderId} - Shipper {Shipper.FullName} ({Shipper.Id}) | Số lần thử: {AttemptCount}/{AppConfig.Instance.DeliveryMaxAttempts}";
}
