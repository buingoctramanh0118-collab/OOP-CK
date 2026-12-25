using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Infrastructure;

namespace DeliveryManagement.App.Models;
public sealed class Payment
{
    public string Id { get; }
    public string OrderId { get; }
    public decimal Amount { get; }
    public PaymentMethod Method { get; }
    public PaymentStatus Status { get; private set; }
    public DateTime? CollectedAt { get; private set; }
    public DateTime? SettledAt { get; private set; }

    public Payment(string id, string orderId, decimal amount, PaymentMethod method)
    {
        if (amount < 0)
        {
            throw new ValidationException("Số tiền thanh toán không được âm.");
        }

        Id = id;
        OrderId = orderId;
        Amount = amount;
        Method = method;
        Status = PaymentStatus.Pending;
    }

    /// <summary>Chờ thu → Đã thu.</summary>
    public void MarkCollected(DateTime at)
    {
        if (Status != PaymentStatus.Pending)
        {
            throw new BusinessRuleException($"Khoản tiền {Id} đã được thu rồi (trạng thái: {Status}).");
        }

        Status = PaymentStatus.Collected;
        CollectedAt = at;
    }

    /// <summary>Đã thu → Đã đối soát. Chưa thu thì không đối soát được.</summary>
    public void MarkSettled(DateTime at)
    {
        if (Status != PaymentStatus.Collected)
        {
            throw new BusinessRuleException(
                Status == PaymentStatus.Settled
                    ? $"Khoản tiền {Id} đã được đối soát."
                    : $"Khoản tiền {Id} chưa thu nên chưa thể đối soát.");
        }

        Status = PaymentStatus.Settled;
        SettledAt = at;
    }

    internal static Payment Restore(string id, string orderId, decimal amount, PaymentMethod method,
        PaymentStatus status, DateTime? collectedAt, DateTime? settledAt)
    {
        var p = new Payment(id, orderId, amount, method)
        {
            Status = status,
            CollectedAt = collectedAt,
            SettledAt = settledAt
        };
        return p;
    }
}
