using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Infrastructure;

namespace DeliveryManagement.App.Models;

public sealed class DeliveryAttempt
{
    public int AttemptNo { get; }
    public bool Success { get; }
    public FailureReason Reason { get; }
    public DateTime At { get; }

    public DeliveryAttempt(int attemptNo, bool success, FailureReason reason, DateTime at)
    {
        if (!success && reason == FailureReason.None)
        {
            throw new ValidationException("Mỗi lần giao thất bại phải nêu lý do.");   // BR8
        }

        AttemptNo = attemptNo;
        Success = success;
        Reason = success ? FailureReason.None : reason;
        At = at;
    }
}
