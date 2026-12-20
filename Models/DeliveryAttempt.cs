using OOP_CK.Common;
using OOP_CK.Enums;
using OOP_CK.Exceptions;

namespace OOP_CK.Models;

public sealed class DeliveryAttempt
{
    public int AttemptNo { get; }
    public DateTime Time { get; }
    public bool Success { get; }
    public FailureReason? Reason { get; }

    public DeliveryAttempt(int attemptNo, DateTime time, bool success, FailureReason? reason)
    {
        AttemptNo = Validator.ValidatePositive(attemptNo, "Số thứ tự lần giao");
        Time = time;
        Success = success;

        if (!success && reason is null)
        {
            throw new ValidationException("Lần giao thất bại bắt buộc phải có lý do (BR8).");
        }

        Reason = success ? null : reason;
    }

    public override string ToString()
        => Success
            ? $"Lần {AttemptNo} ({Time:dd/MM/yyyy HH:mm}): Thành công"
            : $"Lần {AttemptNo} ({Time:dd/MM/yyyy HH:mm}): Thất bại - {Reason}";
}
