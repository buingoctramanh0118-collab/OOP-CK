using OOP_CK.Common;
using OOP_CK.Enums;
using OOP_CK.Exceptions;

namespace OOP_CK.Models;

public class Payment
{
    public string PaymentId { get; }
    public string OrderId { get; }
    public double Amount { get; }
    public PaymentMethod Method { get; }
    public PaymentStatus Status { get; private set; }
    public DateTime? PaidAt { get; private set; }

    public Payment(
        string paymentId,
        string orderId,
        double amount,
        PaymentMethod method,
        PaymentStatus status = PaymentStatus.CHO,
        DateTime? paidAt = null)
    {
        PaymentId = Validator.RequireNonEmpty(paymentId, "Mã thanh toán");
        OrderId = Validator.RequireNonEmpty(orderId, "Mã đơn hàng");
        Amount = Validator.ValidateNonNegative(amount, "Số tiền thanh toán");
        Method = method;
        Status = status;
        PaidAt = paidAt;
    }

    public void MarkCollected(DateTime? collectedAt = null)
    {
        if (Status != PaymentStatus.CHO)
        {
            throw new BusinessRuleException($"Chỉ có thể thu tiền khi trạng thái là CHO (hiện tại: {Status}).");
        }

        Status = PaymentStatus.DA_THU;
        PaidAt = collectedAt ?? DateTime.Now;
    }

    public void MarkSettled()
    {
        if (Status != PaymentStatus.DA_THU)
        {
            throw new BusinessRuleException($"Chỉ có thể đối soát khi trạng thái là DA_THU (hiện tại: {Status}).");
        }

        Status = PaymentStatus.DA_DOI_SOAT;
    }

    public override string ToString()
        => $"[{PaymentId}] Đơn {OrderId} | {Amount:N0}đ | {Method} | {Status}" +
           (PaidAt.HasValue ? $" ({PaidAt.Value:dd/MM/yyyy HH:mm})" : string.Empty);
}
