using OOP_CK.Common;

namespace OOP_CK.Models;

public sealed class Invoice
{
    public string InvoiceNo { get; }
    public string OrderId { get; }
    public double BaseFee { get; }
    public double Surcharge { get; }
    public double Vat { get; }
    public double Total { get; }
    public DateTime IssuedAt { get; }

    public Invoice(
        string invoiceNo,
        string orderId,
        double baseFee,
        double surcharge,
        double vat,
        double total,
        DateTime issuedAt)
    {
        InvoiceNo = Validator.RequireNonEmpty(invoiceNo, "Số hóa đơn");
        OrderId = Validator.RequireNonEmpty(orderId, "Mã đơn hàng");
        BaseFee = Validator.ValidateNonNegative(baseFee, "Cước cơ bản");
        Surcharge = Validator.ValidateNonNegative(surcharge, "Phụ phí");
        Vat = Validator.ValidateNonNegative(vat, "Thuế VAT");
        Total = Validator.ValidateNonNegative(total, "Tổng thanh toán");
        IssuedAt = issuedAt;
    }

    public static Invoice From(Order order, double vatRate, string? invoiceNo = null, DateTime? issuedAt = null)
    {
        ArgumentNullException.ThrowIfNull(order);
        Validator.ValidateNonNegative(vatRate, "Thuế suất VAT");

        double baseFee = order.ShippingFee;
        double surcharge = 0;
        double vat = Math.Round((baseFee + surcharge) * vatRate, 0, MidpointRounding.AwayFromZero);
        double total = baseFee + surcharge + vat;
        string no = string.IsNullOrWhiteSpace(invoiceNo) ? $"INV-{order.OrderId}" : invoiceNo;

        return new Invoice(no, order.OrderId, baseFee, surcharge, vat, total, issuedAt ?? DateTime.Now);
    }

    public override string ToString()
        => $"[{InvoiceNo}] Đơn {OrderId} | Cước: {BaseFee:N0}đ | Phụ phí: {Surcharge:N0}đ | VAT: {Vat:N0}đ | Tổng: {Total:N0}đ ({IssuedAt:dd/MM/yyyy HH:mm})";
}
