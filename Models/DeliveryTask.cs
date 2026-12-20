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
            int maxAttempts = AppConfig.Instance.DeliveryMaxAttempts;
            bool hasSucceeded = false;

            foreach (DeliveryAttempt? attempt in initialAttempts)
            {
                if (attempt is null)
                {
                    throw new ValidationException("Danh sách lần giao không được chứa phần tử null.");
                }

                if (hasSucceeded)
                {
                    throw new BusinessRuleException(
                        "Đơn đã có lần giao thành công, không thể có thêm lần giao khác (BR8).");
                }

                if (_attempts.Count >= maxAttempts)
                {
                    throw new BusinessRuleException(
                        $"Danh sách lần giao vượt quá tối đa {maxAttempts} lần (BR8).");
                }

                int expectedAttemptNo = _attempts.Count + 1;
                if (attempt.AttemptNo != expectedAttemptNo)
                {
                    throw new ValidationException(
                        $"Số thứ tự lần giao không liên tục: kỳ vọng {expectedAttemptNo}, nhận {attempt.AttemptNo} (BR8).");
                }

                _attempts.Add(attempt);
                hasSucceeded = attempt.Success;
            }
        }
    }

    public int AttemptCount => _attempts.Count;

    public bool CanRetry()
    {
        if (_attempts.Count >= AppConfig.Instance.DeliveryMaxAttempts)
        {
            return false;
        }

        DeliveryAttempt? last = LastAttempt();
        return last is null || !last.Success;
    }

    public DeliveryAttempt? LastAttempt() => _attempts.Count > 0 ? _attempts[^1] : null;

    public DeliveryAttempt AddAttempt(bool success, FailureReason? reason, DateTime? time = null)
    {
        DeliveryAttempt? last = LastAttempt();
        if (last is not null && last.Success)
        {
            throw new BusinessRuleException(
                "Đơn đã giao thành công, không thể ghi nhận thêm lần giao (BR8).");
        }

        int maxAttempts = AppConfig.Instance.DeliveryMaxAttempts;
        if (_attempts.Count >= maxAttempts)
        {
            throw new BusinessRuleException(
                $"Đơn hàng đã đạt tối đa {maxAttempts} lần giao (BR8).");
        }

        if (!success && reason is null)
        {
            throw new ValidationException("Báo giao thất bại bắt buộc phải chọn lý do (BR8).");
        }

        DateTime attemptTime = time ?? DateTime.Now;
        if (last is not null && attemptTime < last.Time)
        {
            throw new ValidationException(
                "Thời điểm lần giao mới không được nhỏ hơn lần giao trước đó.");
        }

        var attempt = new DeliveryAttempt(_attempts.Count + 1, attemptTime, success, reason);
        _attempts.Add(attempt);
        return attempt;
    }

    public override string ToString()
        => $"[{TaskId}] Đơn {Order.OrderId} - Shipper {Shipper.FullName} ({Shipper.Id}) | Số lần thử: {AttemptCount}/{AppConfig.Instance.DeliveryMaxAttempts}";
}